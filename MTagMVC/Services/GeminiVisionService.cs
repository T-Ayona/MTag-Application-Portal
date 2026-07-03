using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MTagMVC.Services
{
    /// <summary>
    /// Calls the Gemini Vision API (gemini-2.5-flash) to:
    ///  1. Verify an image looks like a real stamped engine / chassis number.
    ///  2. Extract the number text from it.
    ///  3. Cross-check that the extracted text matches the user-supplied value.
    /// </summary>
    public class GeminiVisionService
    {
        private readonly string _apiKey;
        private readonly IHttpClientFactory _httpFactory;

        private const string Endpoint =
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public GeminiVisionService(IConfiguration config, IHttpClientFactory httpFactory)
        {
            _apiKey = config["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini:ApiKey not configured.");
            _httpFactory = httpFactory;
        }

        // ── Public result type ────────────────────────────────────────────────
        public class VerifyResult
        {
            public bool IsPhysicalStamp { get; set; }   // looks like real metal stamp
            public string ExtractedText { get; set; } = "";
            public bool NumberMatches { get; set; }     // extracted vs user-typed
            public string Message { get; set; } = "";
            public bool Success => IsPhysicalStamp && NumberMatches;
        }

        // ── Main verification method ──────────────────────────────────────────
        public async Task<VerifyResult> VerifyStampedNumberAsync(
            IFormFile imageFile,
            string expectedNumber,
            string imageRole)            // "engine" or "chassis"
        {
            // Convert uploaded file → base64
            string base64;
            using (var ms = new MemoryStream())
            {
                await imageFile.CopyToAsync(ms);
                base64 = Convert.ToBase64String(ms.ToArray());
            }

            string mimeType = imageFile.ContentType.StartsWith("image/")
                ? imageFile.ContentType : "image/jpeg";

            // Build a strict prompt so Gemini returns structured JSON
            string prompt = $@"
You are a vehicle document verification AI.
Examine this image carefully and answer the following about a vehicle {imageRole} number stamped on metal.
 
TASK:
1. Is this image a close-up photograph of a physical, stamped or embossed alphanumeric code on a metal surface (engine block or chassis frame)? Answer YES or NO.
2. If YES, extract the exact alphanumeric text visible in the stamp. Include all characters, no spaces.
3. Does the extracted text match the expected value below (ignore case, ignore spaces/dashes)?
   Expected value: {expectedNumber}
 
Respond ONLY with valid JSON in exactly this format:
{{
  ""isPhysicalStamp"": true,
  ""extractedText"": ""EXACT_TEXT_HERE"",
  ""matches"": true,
  ""reason"": ""One sentence explanation""
}}
If this is NOT a stamped number on metal, set isPhysicalStamp to false, extractedText to """", matches to false,
and explain in reason.
";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt },
                            new
                            {
                                inline_data = new
                                {
                                    mime_type = mimeType,
                                    data      = base64
                                }
                            }
                        }
                    }
                },
                // Forces Gemini to output pure JSON, preventing formatting crashes
                generationConfig = new
                {
                    response_mime_type = "application/json"
                }
            };

            var http = _httpFactory.CreateClient();
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await http.PostAsync($"{Endpoint}?key={_apiKey}", content);
            var rawJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return Fail($"Gemini API error ({response.StatusCode}): {rawJson}");

            // Parse Gemini response
            using var doc = JsonDocument.Parse(rawJson);
            string? geminiText = null;
            try
            {
                geminiText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();
            }
            catch
            {
                return Fail("Could not parse Gemini response.");
            }

            if (string.IsNullOrWhiteSpace(geminiText))
                return Fail("Empty response from Gemini.");

            // Strip markdown fences if present (fallback safety)
            geminiText = geminiText.Trim();
            if (geminiText.StartsWith("```")) geminiText = geminiText.Split('\n', 2)[1];
            if (geminiText.EndsWith("```")) geminiText = geminiText[..^3];
            geminiText = geminiText.Trim();

            // Parse the structured JSON Gemini returned
            try
            {
                using var inner = JsonDocument.Parse(geminiText);
                var root = inner.RootElement;

                bool isStamp = root.GetProperty("isPhysicalStamp").GetBoolean();
                string extracted = root.GetProperty("extractedText").GetString() ?? "";
                bool matches = root.GetProperty("matches").GetBoolean();
                string reason = root.GetProperty("reason").GetString() ?? "";

                return new VerifyResult
                {
                    IsPhysicalStamp = isStamp,
                    ExtractedText = extracted,
                    NumberMatches = matches,
                    Message = reason
                };
            }
            catch
            {
                return Fail($"Could not parse structured Gemini output: {geminiText}");
            }
        }

        private static VerifyResult Fail(string msg) => new()
        {
            IsPhysicalStamp = false,
            ExtractedText = "",
            NumberMatches = false,
            Message = msg
        };
    }
}