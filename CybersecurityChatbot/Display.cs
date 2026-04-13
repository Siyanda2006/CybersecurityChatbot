using System;
using System.Threading;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Manages all console display operations
    /// </summary>
    public class Display
    {
        public void ShowLogo()
        {
            string[] logo = {
                @"    ╔══════════════════════════════════════════════════════════════════════╗",
                @"    ║                                                                          ║",
                @"    ║      ██████╗██╗   ██╗██████╗ ███████╗██████╗ ███████╗██╗   ██╗██████╗    ║",
                @"    ║     ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗██╔════╝╚██╗ ██╔╝██╔══██╗   ║",
                @"    ║     ██║      ╚████╔╝ ██████╔╝███████╗██████╔╝█████╗   ╚████╔╝ ██████╔╝   ║",
                @"    ║     ██║       ╚██╔╝  ██╔══██╗╚════██║██╔══██╗██╔══╝    ╚██╔╝  ██╔══██╗   ║",
                @"    ║     ╚██████╗   ██║   ██████╔╝███████║██║  ██║███████╗   ██║   ██████╔╝   ║",
                @"    ║      ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝╚══════╝   ╚═╝   ╚═════╝    ║",
                @"    ║                                                                          ║",
                @"    ║           ███████╗ █████╗ ███████╗███████╗████████╗██╗   ██╗            ║",
                @"    ║           ██╔════╝██╔══██╗██╔════╝██╔════╝╚══██╔══╝╚██╗ ██╔╝            ║",
                @"    ║           ███████╗███████║█████╗  ███████╗   ██║    ╚████╔╝             ║",
                @"    ║           ╚════██║██╔══██║██╔══╝  ╚════██║   ██║     ╚██╔╝              ║",
                @"    ║           ███████║██║  ██║██║     ███████║   ██║      ██║               ║",
                @"    ║           ╚══════╝╚═╝  ╚═╝╚═╝     ╚══════╝   ╚═╝      ╚═╝               ║",
                @"    ║                                                                          ║",
                @"    ║              Protecting South African Citizens Online                    ║",
                @"    ║                                                                          ║",
                @"    ╚══════════════════════════════════════════════════════════════════════════╝"
            };

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            foreach (string line in logo)
            {
                Console.WriteLine(line);
                Thread.Sleep(5);
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        public void ShowWelcome(string userName)
        {
            WriteColored("\n╔════════════════════════════════════════════════════════════╗\n", ConsoleColor.Green);
            WriteColored($"║  Welcome, {userName}! I'm your Cybersecurity Assistant.  ║\n", ConsoleColor.White);
            WriteColored("║  I'm here to help you stay safe online in South Africa.   ║\n", ConsoleColor.White);
            WriteColored("╚════════════════════════════════════════════════════════════╝\n", ConsoleColor.Green);
        }

        public void ShowMenu()
        {
            WriteColored("\n┌─────────────────── CYBERSECURITY TOPICS ───────────────────┐\n", ConsoleColor.Blue);
            WriteColored("│                                                            │\n", ConsoleColor.Blue);
            WriteColored("│  • Password Safety        • Phishing Emails               │\n", ConsoleColor.White);
            WriteColored("│  • Suspicious Links       • Malware Protection            │\n", ConsoleColor.White);
            WriteColored("│  • Two-Factor Auth        • Software Updates              │\n", ConsoleColor.White);
            WriteColored("│  • Social Engineering     • Safe Browsing                 │\n", ConsoleColor.White);
            WriteColored("│                                                            │\n", ConsoleColor.Blue);
            WriteColored("└────────────────────────────────────────────────────────────┘\n", ConsoleColor.Blue);

            WriteColored("\n💡 TIPS:\n", ConsoleColor.DarkYellow);
            WriteColored("   • Type any topic above to learn more\n", ConsoleColor.White);
            WriteColored("   • Ask 'How are you?' or 'What is your purpose?'\n", ConsoleColor.White);
            WriteColored("   • Type 'exit' to quit, 'clear' to clear screen\n", ConsoleColor.White);
            WriteColored("   • Type 'help' to see this menu again\n\n", ConsoleColor.White);
        }

        public void TypeMessage(string message)
        {
            WriteColored("\n🤖 Bot > ", ConsoleColor.Magenta);
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(10);
            }
            Console.WriteLine("\n");
        }

        public void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
    }
}