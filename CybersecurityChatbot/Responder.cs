using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Handles all response logic using keyword matching
    /// </summary>
    public class Responder
    {
        private Dictionary<string, string> replies;
        private Random random;

        public Responder()
        {
            random = new Random();
            LoadReplies();
        }

        private void LoadReplies()
        {
            replies = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // General conversation
                ["how are you"] = "I'm operating safely and ready to help you learn about cybersecurity! No viruses here!",
                ["purpose"] = "My purpose is to educate South African citizens about cybersecurity threats like phishing, malware, and social engineering.",
                ["what can i ask"] = "You can ask me about: Password safety, Phishing emails, Suspicious links, Malware protection, Two-Factor Authentication, Software updates, or Social engineering.",

                // Password safety
                ["password"] = GetPasswordTips(),
                ["passwords"] = GetPasswordTips(),

                // Phishing
                ["phishing"] = GetPhishingTips(),

                // Links
                ["links"] = GetLinkTips(),
                ["suspicious link"] = GetLinkTips(),
                ["url"] = GetLinkTips(),

                // Malware
                ["malware"] = GetMalwareTips(),
                ["virus"] = GetMalwareTips(),

                // 2FA
                ["2fa"] = GetTwoFactorTips(),
                ["two factor"] = GetTwoFactorTips(),

                // Updates
                ["update"] = GetUpdateTips(),
                ["updates"] = GetUpdateTips(),

                // Social engineering
                ["social engineering"] = GetSocialTips(),
                ["scam"] = GetSocialTips(),

                // Safe browsing
                ["safe browsing"] = GetBrowsingTips(),
                ["browsing"] = GetBrowsingTips(),

                // Greetings
                ["hello"] = "Hello! Ready to boost your cybersecurity knowledge today?",
                ["hi"] = "Hi there! Ask me about password safety, phishing, or other cybersecurity topics!",
                ["hey"] = "Hey! I'm here to help you stay safe online. What would you like to learn about?"
            };
        }

        public string GetReply(string userInput, string userName)
        {
            string lowerInput = userInput.ToLower().Trim();

            // Check for keyword matches
            foreach (var pair in replies)
            {
                if (lowerInput.Contains(pair.Key))
                {
                    return pair.Value;
                }
            }

            // Handle questions
            if (lowerInput.StartsWith("what") || lowerInput.StartsWith("how") || lowerInput.StartsWith("why"))
            {
                return GetQuestionReply(userName);
            }

            // Default response
            return GetDefaultReply(userName);
        }

        private string GetPasswordTips()
        {
            return "🔐 PASSWORD SAFETY:\n\n" +
                   "✓ Use 12+ characters with uppercase, lowercase, numbers & symbols\n" +
                   "✓ Never reuse passwords across different accounts\n" +
                   "✓ Use a password manager (Bitwarden, LastPass)\n" +
                   "✓ Enable Two-Factor Authentication (2FA)\n\n" +
                   "✗ Avoid personal info (birthdays, names, pet names)\n" +
                   "✗ Never share passwords via email or phone";
        }

        private string GetPhishingTips()
        {
            return "🎣 SPOT PHISHING:\n\n" +
                   "⚠️ RED FLAGS:\n" +
                   "• Urgent language demanding immediate action\n" +
                   "• Poor grammar and spelling mistakes\n" +
                   "• Suspicious sender email addresses\n" +
                   "• Unexpected attachments or links\n" +
                   "• Requests for personal information\n\n" +
                   "✓ Always hover over links before clicking\n" +
                   "✓ Contact the organisation directly to verify";
        }

        private string GetLinkTips()
        {
            return "🔗 SUSPICIOUS LINKS:\n\n" +
                   "✓ CHECK BEFORE CLICKING:\n" +
                   "• Hover over links to see the actual URL\n" +
                   "• Look for 'https://' and padlock icon\n" +
                   "• Verify domain names are spelled correctly\n" +
                   "• Be cautious with shortened links (bit.ly, tinyurl)\n\n" +
                   "💡 When in doubt, type the website address manually!";
        }

        private string GetMalwareTips()
        {
            return "🦠 MALWARE PROTECTION:\n\n" +
                   "✓ Keep antivirus software UPDATED\n" +
                   "✓ Only download from official sources\n" +
                   "✓ Never enable macros from unknown senders\n" +
                   "✓ Be cautious of unknown USB drives\n" +
                   "✓ Regularly backup important files\n\n" +
                   "⚠️ If infected: Disconnect from network and run antivirus scan!";
        }

        private string GetTwoFactorTips()
        {
            return "🔐 TWO-FACTOR AUTHENTICATION (2FA):\n\n" +
                   "2FA adds an extra layer of security:\n" +
                   "• Something you KNOW (password)\n" +
                   "• Something you HAVE (phone, security key)\n\n" +
                   "✅ BEST METHODS:\n" +
                   "1. Authentication apps (Google Authenticator, Authy)\n" +
                   "2. Hardware security keys (YubiKey)\n" +
                   "3. SMS codes (better than nothing)\n\n" +
                   "⚠️ NEVER share your 2FA codes with anyone!";
        }

        private string GetUpdateTips()
        {
            return "🔄 SOFTWARE UPDATES:\n\n" +
                   "Updates fix security vulnerabilities that hackers exploit!\n\n" +
                   "✓ Enable automatic updates when possible\n" +
                   "✓ Update your: OS, browser, apps, antivirus\n" +
                   "✓ Don't postpone updates - they protect you\n\n" +
                   "⚠️ Hackers exploit unpatched systems within hours!";
        }

        private string GetSocialTips()
        {
            return "🎭 SOCIAL ENGINEERING:\n\n" +
                   "Psychological manipulation to steal information\n\n" +
                   "COMMON TACTICS:\n" +
                   "• Pretending to be tech support or bank staff\n" +
                   "• Creating fake emergencies to rush you\n" +
                   "• Offering free gifts or prizes\n\n" +
                   "🛡️ PROTECTION:\n" +
                   "• Verify identities through official channels\n" +
                   "• Never share sensitive information over phone\n" +
                   "• If it feels wrong, it probably is!";
        }

        private string GetBrowsingTips()
        {
            return "🌐 SAFE BROWSING:\n\n" +
                   "✓ DO'S:\n" +
                   "• Use HTTPS websites (padlock icon)\n" +
                   "• Keep browser updated\n" +
                   "• Use ad-blockers and privacy extensions\n" +
                   "• Clear cookies and cache regularly\n\n" +
                   "✗ DON'TS:\n" +
                   "• Don't save passwords in browsers\n" +
                   "• Don't ignore security warnings\n" +
                   "• Don't download from untrusted sites";
        }

        private string GetQuestionReply(string userName)
        {
            string[] replies = {
                $"Great question, {userName}! Ask me about 'password', 'phishing', 'links', 'malware', '2fa', or 'updates'.",
                $"I love curious minds, {userName}! Try asking about 'password safety' or 'how to spot phishing emails'.",
                $"Excellent question! Ask about a specific topic like 'malware protection' or 'safe browsing'."
            };
            return replies[random.Next(replies.Length)];
        }

        private string GetDefaultReply(string userName)
        {
            string[] replies = {
                $"I'm not sure I understand, {userName}. Type 'help' to see topics I can assist with!",
                $"Hmm, that's outside my knowledge, {userName}. Try 'password', 'phishing', or 'links'.",
                $"I want to help you stay safe, {userName}, but I didn't catch that. Try 'phishing' or 'password'."
            };
            return replies[random.Next(replies.Length)];
        }
    }
}