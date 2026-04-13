using System;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Entry point for the Cybersecurity Awareness Chatbot
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Set console title (works on Windows)
            try
            {
                Console.Title = "Cybersecurity Awareness Bot - South Africa";
            }
            catch
            {
                // Ignore if title can't be set
            }

            try
            {
                // Create and run the chatbot
                Chatbot bot = new Chatbot();
                bot.Start();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[!] Critical Error: {ex.Message}");
                Console.WriteLine("[!] Please restart the application.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
}