using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MTagMVC.Services
{
    public class EmailService
    {
        private readonly string _apiKey;
        private readonly string _senderEmail;
        private readonly string _senderName;

        public EmailService(IConfiguration configuration)
        {
            _apiKey = configuration["Brevo:ApiKey"] ?? "";
            _senderEmail = configuration["Brevo:SenderEmail"] ?? "";
            _senderName = configuration["Brevo:SenderName"] ?? "M-Tag Portal";
        }

        // ── Core send method ─────────────────────────────────────────────────
        // A NEW HttpClient is created per call to avoid Singleton threading issues
        // and SSL certificate problems.
        private async Task SendEmailAsync(string toEmail, string toName,
                                          string subject, string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(_apiKey) ||
                _apiKey == "YOUR_BREVO_API_KEY_HERE" ||
                string.IsNullOrWhiteSpace(_senderEmail) ||
                _senderEmail == "YOUR_VERIFIED_SENDER_EMAIL@gmail.com")
            {
                Console.WriteLine("[EmailService] ⚠️ Brevo API key or sender email " +
                                  "not configured in appsettings.json — skipping email.");
                return;
            }

            try
            {
                // ── Create a fresh HttpClient per call with SSL handler ───────
                var handler = new HttpClientHandler
                {
                    // Accepts Brevo HTTPS certificate properly
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using var client = new HttpClient(handler);

                // ── Set headers ───────────────────────────────────────────────
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("api-key", _apiKey);
                client.DefaultRequestHeaders.Accept
                      .Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // ── Build JSON payload ────────────────────────────────────────
                var payload = new
                {
                    sender = new { name = _senderName, email = _senderEmail },
                    to = new[] { new { email = toEmail, name = toName } },
                    subject = subject,
                    htmlContent = htmlBody
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // ── POST to Brevo HTTPS endpoint ──────────────────────────────
                var response = await client.PostAsync(
                    "https://api.brevo.com/v3/smtp/email", content);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[EmailService] ✅ Email sent to {toEmail} " +
                                      $"| Subject: {subject}");
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[EmailService] ❌ Brevo error " +
                                      $"{(int)response.StatusCode}: {err}");
                }
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"[EmailService] ❌ HTTP connection error: {httpEx.Message}");
            }
            catch (TaskCanceledException timeoutEx)
            {
                Console.WriteLine($"[EmailService] ❌ Request timed out: {timeoutEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmailService] ❌ Unexpected error: {ex.Message}");
            }
        }

        // ── Email 1: Application Submitted ───────────────────────────────────
        public async Task SendApplicationSubmittedEmail(string toEmail, string fullName)
        {
            const string subject = "✅ M-Tag Application Submitted Successfully";

            string html = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'>
  <style>
    body        {{ font-family:Arial,sans-serif; background:#f4f4f4; margin:0; padding:0; }}
    .container  {{ max-width:600px; margin:30px auto; background:#ffffff;
                   border-radius:12px; overflow:hidden;
                   box-shadow:0 4px 20px rgba(0,0,0,0.1); }}
    .header     {{ background:linear-gradient(135deg,#0891b2,#00d4ff);
                   padding:30px 40px; text-align:center; }}
    .header h1  {{ color:#fff; margin:0; font-size:24px; letter-spacing:1px; }}
    .header p   {{ color:rgba(255,255,255,0.85); margin:6px 0 0; font-size:13px; }}
    .body       {{ padding:35px 40px; color:#333; }}
    .body h2    {{ color:#0891b2; font-size:20px; margin-bottom:8px; }}
    .body p     {{ line-height:1.7; font-size:15px; }}
    .badge      {{ display:inline-block; background:#e0f7fa; color:#0891b2;
                   border:1px solid #b2ebf2; border-radius:20px;
                   padding:6px 18px; font-weight:bold;
                   font-size:14px; margin:16px 0; }}
    .steps      {{ background:#f8f9fa; border-radius:8px; padding:20px 24px;
                   margin:20px 0; border-left:4px solid #00d4ff; }}
    .steps p    {{ margin:6px 0; font-size:14px; color:#555; }}
    .footer     {{ text-align:center; padding:20px 40px; background:#f4f4f4;
                   color:#999; font-size:12px; }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>
      <h1>🏷️ M-Tag Portal</h1>
      <p>Pakistan National Motorway Tag System</p>
    </div>
    <div class='body'>
      <h2>Dear {fullName},</h2>
      <p>
        Thank you for applying for your <strong>M-Tag</strong>!
        We have successfully received your application and all uploaded documents.
      </p>
      <div class='badge'>📋 Status: Under Review</div>
      <div class='steps'>
        <p>🔍 <strong>What happens next?</strong></p>
        <p>1. Our team will verify your CNIC and vehicle registration documents.</p>
        <p>2. Your application will be reviewed within <strong>3–5 business days</strong>.</p>
        <p>3. You will receive another email once a decision is made.</p>
        <p>4. If approved, your M-Tag ID and receipt will be available in the portal.</p>
      </div>
      <p>
        You can track your application status anytime by logging into
        the <strong>M-Tag Portal</strong>.
      </p>
      <p style='color:#777; font-size:13px; margin-top:24px;'>
        If you did not submit this application, please contact support immediately.
      </p>
    </div>
    <div class='footer'>
      &copy; {DateTime.Now.Year} M-Tag Portal &nbsp;|&nbsp;
      This is an automated email, please do not reply.
    </div>
  </div>
</body>
</html>";

            await SendEmailAsync(toEmail, fullName, subject, html);
        }

        // ── Email 2: Application Approved ─────────────────────────────────────
        public async Task SendApplicationApprovedEmail(
            string toEmail, string fullName, string mtagId)
        {
            const string subject = "🎉 Congratulations! Your M-Tag Application is Approved";

            string html = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'>
  <style>
    body        {{ font-family:Arial,sans-serif; background:#f4f4f4; margin:0; padding:0; }}
    .container  {{ max-width:600px; margin:30px auto; background:#ffffff;
                   border-radius:12px; overflow:hidden;
                   box-shadow:0 4px 20px rgba(0,0,0,0.1); }}
    .header     {{ background:linear-gradient(135deg,#00b894,#00d4ff);
                   padding:30px 40px; text-align:center; }}
    .header h1  {{ color:#fff; margin:0; font-size:24px; letter-spacing:1px; }}
    .header p   {{ color:rgba(255,255,255,0.85); margin:6px 0 0; font-size:13px; }}
    .body       {{ padding:35px 40px; color:#333; }}
    .body h2    {{ color:#00b894; font-size:20px; margin-bottom:8px; }}
    .body p     {{ line-height:1.7; font-size:15px; }}
    .mtag-box   {{ background:linear-gradient(135deg,#e0fdf4,#f0fdfa);
                   border:2px solid #00b894; border-radius:12px;
                   padding:20px 28px; text-align:center; margin:20px 0; }}
    .mtag-box p {{ margin:0; font-size:13px; color:#555; }}
    .mtag-id    {{ font-size:28px; font-weight:bold; color:#00b894;
                   letter-spacing:3px; margin:8px 0; }}
    .steps      {{ background:#f8f9fa; border-radius:8px; padding:20px 24px;
                   margin:20px 0; border-left:4px solid #00b894; }}
    .steps p    {{ margin:6px 0; font-size:14px; color:#555; }}
    .btn        {{ display:inline-block;
                   background:linear-gradient(135deg,#0891b2,#00d4ff);
                   color:#fff; text-decoration:none; padding:13px 32px;
                   border-radius:8px; font-weight:bold;
                   font-size:15px; margin-top:16px; }}
    .footer     {{ text-align:center; padding:20px 40px; background:#f4f4f4;
                   color:#999; font-size:12px; }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>
      <h1>🏷️ M-Tag Portal</h1>
      <p>Pakistan National Motorway Tag System</p>
    </div>
    <div class='body'>
      <h2>Congratulations, {fullName}! 🎉</h2>
      <p>
        We are pleased to inform you that your
        <strong>M-Tag application has been approved</strong> by our team.
        Your M-Tag is now active!
      </p>
      <div class='mtag-box'>
        <p>Your M-Tag ID</p>
        <div class='mtag-id'>{mtagId}</div>
        <p>Keep this ID safe — you will need it at toll booths.</p>
      </div>
      <div class='steps'>
        <p>📌 <strong>Next Steps:</strong></p>
        <p>1. Log in to the M-Tag Portal.</p>
        <p>2. Go to <strong>Application Status</strong> to view your approved application.</p>
        <p>3. Click <strong>Print Receipt</strong> to download your official receipt.</p>
        <p>4. Your wallet has been credited with the welcome balance (PKR 500).</p>
      </div>
      <p>
        Your M-Tag is now linked to your registered vehicle.
        You can recharge your wallet anytime from the portal.
      </p>
      <p style='color:#777; font-size:13px; margin-top:24px;'>
        If you have any questions, please use the
        <em>Register Complaint</em> feature inside the portal.
      </p>
    </div>
    <div class='footer'>
      &copy; {DateTime.Now.Year} M-Tag Portal &nbsp;|&nbsp;
      This is an automated email, please do not reply.
    </div>
  </div>
</body>
</html>";

            await SendEmailAsync(toEmail, fullName, subject, html);
        }

        // ── Email 3: Application Rejected ─────────────────────────────────────
        public async Task SendApplicationRejectedEmail(
            string toEmail, string fullName, string? reason)
        {
            const string subject = "❌ M-Tag Application Update — Action Required";

            string reasonBlock = string.IsNullOrWhiteSpace(reason)
                ? "<p>No specific reason was provided. " +
                  "Please contact support for more details.</p>"
                : $"<div class='reason-box'>" +
                  $"<p><strong>Reason:</strong></p><p>{reason}</p></div>";

            string html = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'>
  <style>
    body         {{ font-family:Arial,sans-serif; background:#f4f4f4; margin:0; padding:0; }}
    .container   {{ max-width:600px; margin:30px auto; background:#ffffff;
                    border-radius:12px; overflow:hidden;
                    box-shadow:0 4px 20px rgba(0,0,0,0.1); }}
    .header      {{ background:linear-gradient(135deg,#d63031,#e17055);
                    padding:30px 40px; text-align:center; }}
    .header h1   {{ color:#fff; margin:0; font-size:24px; letter-spacing:1px; }}
    .header p    {{ color:rgba(255,255,255,0.85); margin:6px 0 0; font-size:13px; }}
    .body        {{ padding:35px 40px; color:#333; }}
    .body h2     {{ color:#d63031; font-size:20px; margin-bottom:8px; }}
    .body p      {{ line-height:1.7; font-size:15px; }}
    .reason-box  {{ background:#fff5f5; border:1px solid #ffcccc;
                    border-radius:8px; padding:16px 20px;
                    margin:16px 0; color:#c0392b; font-size:14px; }}
    .steps       {{ background:#f8f9fa; border-radius:8px; padding:20px 24px;
                    margin:20px 0; border-left:4px solid #e17055; }}
    .steps p     {{ margin:6px 0; font-size:14px; color:#555; }}
    .footer      {{ text-align:center; padding:20px 40px; background:#f4f4f4;
                    color:#999; font-size:12px; }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>
      <h1>🏷️ M-Tag Portal</h1>
      <p>Pakistan National Motorway Tag System</p>
    </div>
    <div class='body'>
      <h2>Dear {fullName},</h2>
      <p>
        We regret to inform you that your
        <strong>M-Tag application has been rejected</strong>
        after review by our team.
      </p>
      {reasonBlock}
      <div class='steps'>
        <p>🔄 <strong>What can you do?</strong></p>
        <p>1. Log in to the M-Tag Portal and review the rejection details.</p>
        <p>2. Correct any issues with your documents or information.</p>
        <p>3. Re-submit a new application with the correct details.</p>
        <p>4. Use <em>Register Complaint</em> if you believe this is an error.</p>
      </div>
      <p>
        We apologise for any inconvenience. Our team is here to help you
        complete your M-Tag registration successfully.
      </p>
    </div>
    <div class='footer'>
      &copy; {DateTime.Now.Year} M-Tag Portal &nbsp;|&nbsp;
      This is an automated email, please do not reply.
    </div>
  </div>
</body>
</html>";

            await SendEmailAsync(toEmail, fullName, subject, html);
        }
    }
}
