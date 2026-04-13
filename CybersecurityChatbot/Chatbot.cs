using System;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Main chatbot class that orchestrates all functionality
    /// </summary>
    public class Chatbot
    {
        // Private fields
        private Greeting greetingService;
        private Display displayService;
        private Responder responderService;
        private string userName;
        private bool isRunning;

        // Constructor
        public Chatbot()
        {
            // Initialize all services
            greetingService = new Greeting();
            displayService = new Display();
            responderService = new Responder();
            isRunning = true;
            userName = string.Empty;
        }

        // Public method to start the chatbot
        public void Start()
        {
            // Display ASCII art header
            displayService.ShowLogo();

            // Play voice greeting
            greetingService.PlayWelcome();

            // Get user name with validation
            GetUserName();

            // Display personalized welcome
            displayService.ShowWelcome(userName);
            displayService.ShowMenu();

            // Start conversation loop
            RunConversation();
        }

        private void GetUserName()
        {
            while (true)
            {
                displayService.WriteColored("\n┌────────────────────────────────────────┐\n", ConsoleColor.Cyan);
                displayService.WriteColored("│         WELCOME TO THE CHATBOT        │\n", ConsoleColor.Yellow);
                displayService.WriteColored("└────────────────────────────────────────┘\n", ConsoleColor.Cyan);

                Console.Write("\n[?] Please enter your name: ");
                string? input = Console.ReadLine();

                // Input validation - cannot be empty
                if (string.IsNullOrWhiteSpace(input))
                {
                    displayService.WriteColored("\n[!] Name cannot be empty. Please try again.\n", ConsoleColor.Red);
                    continue;
                }

                // Validate name length
                if (input.Length > 50)
                {
                    displayService.WriteColored("\n[!] Name is too long (maximum 50 characters).\n", ConsoleColor.Red);
                    continue;
                }

                // Validate only letters, spaces, hyphens
                bool isValid = true;
                foreach (char c in input)
                {
                    if (!char.IsLetter(c) && c != ' ' && c != '-')
                    {
                        isValid = false;
                        break;
                    }
                }

                if (!isValid)
                {
                    displayService.WriteColored("\n[!] Name can only contain letters, spaces, and hyphens.\n", ConsoleColor.Red);
                    continue;
                }

                userName = input.Trim();
                break;
            }
        }

        private void RunConversation()
        {
            displayService.WriteColored("\n[*] Type 'exit' to quit or 'help' to see available topics\n", ConsoleColor.DarkGray);

            while (isRunning)
            {
                // Get user input with custom prompt
                displayService.WriteColored($"\n┌─[{userName}]\n", ConsoleColor.DarkGray);
                displayService.WriteColored("└──> ", ConsoleColor.Green);
                string? userInput = Console.ReadLine();

                // Handle empty input
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    displayService.WriteColored("\n[!] I didn't understand that. Could you please type something?\n", ConsoleColor.Red);
                    displayService.WriteColored("[?] Try asking about 'password', 'phishing', or type 'help'\n", ConsoleColor.Yellow);
                    continue;
                }

                string lowerInput = userInput.ToLower().Trim();

                // Process commands
                if (lowerInput == "exit" || lowerInput == "quit" || lowerInput == "bye")
                {
                    ExitChatbot();
                }
                else if (lowerInput == "help")
                {
                    displayService.ShowMenu();
                }
                else if (lowerInput == "clear" || lowerInput == "cls")
                {
                    Console.Clear();
                    displayService.ShowLogo();
                }
                else
                {
                    // Generate and display response with typing effect
                    string response = responderService.GetReply(userInput, userName);
                    displayService.TypeMessage(response);
                }
            }
        }

        private void ExitChatbot()
        {
            isRunning = false;

            displayService.WriteColored("\n╔════════════════════════════════════════════════════════════╗\n", ConsoleColor.Cyan);
            displayService.WriteColored($"║  Thank you for using the Cybersecurity Assistant, {userName}! ║\n", ConsoleColor.White);
            displayService.WriteColored("║                                                           ║\n", ConsoleColor.Cyan);
            displayService.WriteColored("║  REMEMBER:                                                 ║\n", ConsoleColor.Yellow);
            displayService.WriteColored("║  • Always verify links before clicking                   ║\n", ConsoleColor.White);
            displayService.WriteColored("║  • Use strong, unique passwords                         ║\n", ConsoleColor.White);
            displayService.WriteColored("║  • Enable two-factor authentication                     ║\n", ConsoleColor.White);
            displayService.WriteColored("║  • Keep your software updated                           ║\n", ConsoleColor.White);
            displayService.WriteColored("║                                                           ║\n", ConsoleColor.Cyan);
            displayService.WriteColored("║  Stay safe online!                                       ║\n", ConsoleColor.Green);
            displayService.WriteColored("╚════════════════════════════════════════════════════════════╝\n", ConsoleColor.Cyan);

            displayService.WriteColored("\nPress any key to exit...", ConsoleColor.DarkGray);
            Console.ReadKey();
        }
    }
}