namespace MTagMVC.Services
{
    public class ChatbotService
    {
        private readonly List<(string[] keywords, string response)> _knowledge;

        public ChatbotService()
        {
            _knowledge = new List<(string[] keywords, string response)>
            {
                (new[] { "hello", "hi", "hey", "salam", "assalam", "greet", "start", "help me", "assist" },
                    "Hello! I am M-Tag AI, your M-Tag assistant. I can help you with registration, application, delivery, and recharging. How can I assist you today?"),

                (new[] { "who made", "who developed", "who created", "developer", "built by", "who built", "who is developer", "application developer", "app developer", "developed this", "made this", "created this", "who designed" },
                    "This system was developed by Abdullah Irfan using C# ASP.NET, HTML, CSS, JS, and Bootstrap. It is designed to digitally apply, manage, and recharge motorway tags."),

                (new[] { "what is mtag", "what is m-tag", "about mtag", "explain mtag", "what are you", "tell me about", "what does mtag", "what does m-tag", "mtag system", "m-tag system", "what is this", "what this app" },
                    "M-Tag is an electronic toll collection system by NHA for cashless, non-stop toll payments on motorways. It costs ~Rs. 250 as a one-time fee with no monthly charges. Without M-Tag, you pay a 25% to 50% extra fine at toll plazas."),

                (new[] { "cost", "fee", "price", "how much", "charges", "charge", "rs", "rupee", "rupees", "amount", "money", "pay", "payment", "250", "500" },
                    "M-Tag costs approximately Rs. 250 as a one-time fee — no monthly fees, no renewal needed. Home delivery costs an extra Rs. 500, while pickup from M-Tag Centers is free."),

                (new[] { "apply", "how to apply", "application", "register mtag", "get mtag", "new application", "submit application", "apply for", "how do i apply", "want mtag", "need mtag" },
                    "First add your vehicle under 'Add Vehicle', then go to 'Apply M-Tag', select your vehicle, upload your CNIC picture, and submit. You will receive an email and SMS once your application is approved."),

                (new[] { "vehicle", "add vehicle", "register vehicle", "car", "bike", "truck", "bus", "wagon", "my car", "my bike", "plate", "registration card", "reg card", "vehicle number", "engine", "chassis" },
                    "Go to 'Add Vehicle' from the menu, select your vehicle type, enter plate/engine/chassis numbers, select your city, and upload a photo of your registration card."),

                (new[] { "delivery", "home delivery", "pickup", "receive", "get sticker", "deliver", "address", "home", "4-5", "courier", "collect", "collection" },
                    "Home Delivery costs Rs. 500 and takes 4-5 days. Free Pickup takes 1-2 days from M-Tag Centers at all major Toll Plazas, open 9 AM to 5 PM."),

                (new[] { "install", "sticker", "windscreen", "windshield", "how to use", "use mtag", "apply sticker", "stick", "paste", "put sticker", "place sticker", "fix sticker" },
                    "Gently remove the M-Tag sticker from its backing and apply it to the inside center-top of your vehicle's windscreen. Make sure the glass is clean and dry before applying."),

                (new[] { "recharge", "top up", "topup", "add money", "balance", "wallet", "low balance", "add funds", "credit", "fund", "easypaisa", "jazzcash", "mobile wallet", "online payment", "topup" },
                    "You can recharge via EasyPaisa, JazzCash, M-Tag booths, or online through your dashboard. If your balance falls below Rs. 200 you will get a low-balance alert, and a negative balance will prevent the barrier from opening."),

                (new[] { "status", "check status", "my application", "approved", "pending", "rejected", "application status", "track", "progress", "where is my", "how long", "still pending" },
                    "Go to 'My Applications' in your dashboard to check your application status. It will show Pending, Approved, or Rejected with a reason if applicable."),

                (new[] { "transaction", "history", "payment history", "wallet history", "record", "logs", "past", "previous", "deduction", "toll history", "balance history" },
                    "You can view your full transaction history from the 'Transaction History' page in your dashboard, showing all recharges and toll deductions."),

                (new[] { "complaint", "issue", "problem", "not working", "wrong", "error", "bug", "glitch", "fault", "report", "lodge", "raise complaint", "file complaint" },
                    "Click 'Register Complaint' in the navigation menu to submit your issue. Our team will respond within 1 week. You can also call +92 51 1234567 or email support@mtag-system.com."),

                (new[] { "contact", "support", "help", "phone", "email", "number", "reach", "call", "helpline", "customer service", "customer care", "whatsapp" },
                    "You can reach M-Tag support at +92 51 1234567 or support@mtag-system.com. You can also register a complaint directly from the navbar."),

                (new[] { "toll", "toll plaza", "motorway", "highway", "barrier", "nha", "gate", "plaza", "booth", "m1", "m2", "lahore", "islamabad", "peshawar", "multan" },
                    "M-Tag works at all NHA toll plazas. Drive into the M-Tag lane and the toll is automatically deducted. Without M-Tag you pay a 25-50% surcharge."),

                (new[] { "center", "centers", "offices", "locations", "cities", "where", "pickup point", "office", "nearest", "near me", "find" },
                    "M-Tag Centers are located at all major Toll Plazas on Pakistan's motorway network. They operate from 9 AM to 5 PM for free pickup."),

                (new[] { "login", "sign in", "password", "forgot", "cant login", "cannot login", "access", "account" },
                    "Click 'Login' in the navigation bar and enter your registered email and password to access your dashboard."),

                (new[] { "register", "sign up", "new account", "create account", "join", "new user", "signup" },
                    "Click 'Register' in the navigation bar, fill in your full name, CNIC, email, and create a password to get started."),

                (new[] { "receipt", "print", "certificate", "download", "invoice", "proof" },
                    "Go to 'My Applications', open your application, and click 'Print Receipt' to get a printable copy of your application details."),

                (new[] { "fine", "penalty", "surcharge", "extra", "overpay", "without mtag", "no mtag" },
                    "Without M-Tag, you are charged a 25% to 50% extra surcharge at toll plazas on top of the normal toll amount. M-Tag deducts only the standard toll fee."),

                (new[] { "time", "how long", "days", "duration", "wait", "waiting", "how many days", "approval time" },
                    "Application review takes up to 24 hours. Home delivery takes 4-5 days after approval. Free pickup is available within 1-2 days from M-Tag Centers."),

                (new[] { "cnic", "national id", "identity", "id card", "verification", "verify" },
                    "You need to upload a clear photo of your CNIC front during the M-Tag application. Make sure the image is not blurry and all details are visible for quick approval."),

                (new[] { "thank", "thanks", "thankyou", "thank you", "great", "perfect", "ok", "okay", "got it", "understood", "noted", "good", "nice", "awesome" },
                    "You're welcome! Feel free to ask if you have any other M-Tag related questions. I'm here to help!"),

                (new[] { "bye", "goodbye", "exit", "close", "done", "finish", "that's all", "nothing else" },
                    "Thank you for using M-Tag AI! Drive safely and enjoy seamless motorway travel with your M-Tag. Goodbye!"),
            };
        }

        public string GetResponse(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return "Please type a message so I can assist you.";

            string lower = userMessage.ToLower().Trim();

            foreach (var (keywords, response) in _knowledge)
            {
                if (keywords.Any(k => lower.Contains(k)))
                    return response;
            }

            if (lower.Length < 4)
                return "Could you please provide more details so I can assist you better?";

            return "I can only assist with M-Tag related topics such as registration, application, delivery, recharging, and toll usage. Please ask something related to M-Tag services.";
        }
    }
}