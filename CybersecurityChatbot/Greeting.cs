using System;
using System.IO;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Handles the voice greeting playback
    /// </summary>
    public class Greeting
    {
        private string audioPath;

        public Greeting()
        {
            audioPath = FindAudioFile();
        }

        private string FindAudioFile()
        {
            // Get the base directory (where the .exe is running)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            // Option 1: Check in the output folder's audio directory
            string path1 = Path.Combine(baseDir, "audio", "greeting.wav");

            // Option 2: Go up 3 levels to find the project root (bin/Debug/net8.0/ -> project root)
            DirectoryInfo? projectDir = Directory.GetParent(baseDir); // bin/Debug/
            projectDir = projectDir?.Parent; // bin/
            projectDir = projectDir?.Parent; // Project root (CybersecurityChatbot/)

            string path2 = projectDir != null
                ? Path.Combine(projectDir.FullName, "audio", "greeting.wav")
                : null;

            // Option 3: Check the solution folder (one level up from project)
            string path3 = projectDir?.Parent != null
                ? Path.Combine(projectDir.Parent.FullName, "CybersecurityChatbot", "audio", "greeting.wav")
                : null;

            // Option 4: Check current working directory
            string path4 = Path.Combine(Directory.GetCurrentDirectory(), "audio", "greeting.wav");

            // Print debug info
            Console.WriteLine($"[Debug] Looking for audio file...");
            Console.WriteLine($"[Debug] Running from: {baseDir}");

            // Check each location
            if (File.Exists(path1))
            {
                Console.WriteLine($"[Debug] Found at: {path1}");
                return path1;
            }
            else if (path2 != null && File.Exists(path2))
            {
                Console.WriteLine($"[Debug] Found at: {path2}");
                return path2;
            }
            else if (path3 != null && File.Exists(path3))
            {
                Console.WriteLine($"[Debug] Found at: {path3}");
                return path3;
            }
            else if (File.Exists(path4))
            {
                Console.WriteLine($"[Debug] Found at: {path4}");
                return path4;
            }

            // If not found, return the first path (will show error later)
            Console.WriteLine($"[Debug] Audio not found. Expected at: {path1}");
            return path1;
        }

        public void PlayWelcome()
        {
            // Check if audio file exists
            if (!File.Exists(audioPath))
            {
                Console.WriteLine("\n[!] Welcome audio file not found.");
                Console.WriteLine("[!] To fix this, do ONE of the following:\n");
                Console.WriteLine("OPTION 1: Copy your audio file to:");
                Console.WriteLine($"   {AppDomain.CurrentDomain.BaseDirectory}audio\\greeting.wav");
                Console.WriteLine("\nOPTION 2: Update your .csproj file (recommended)");
                Console.WriteLine("   Add this to your CybersecurityChatbot.csproj:");
                Console.WriteLine("   <ItemGroup>");
                Console.WriteLine("     <None Update=\"audio\\**\\*\">");
                Console.WriteLine("       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>");
                Console.WriteLine("     </None>");
                Console.WriteLine("   </ItemGroup>\n");
                Console.WriteLine("[!] Continuing with text-only mode.\n");
                return;
            }

            // Audio file found - play it
            try
            {
                PlayAudioFile();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Could not play audio: {ex.Message}");
                Console.WriteLine("[!] Continuing with text-only mode.\n");
            }
        }

        private void PlayAudioFile()
        {
            Console.WriteLine("[🔊] Playing voice greeting...");

            // Try to play the audio on Windows
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    // Use Windows Media Player as a simpler alternative
                    Type? wmpType = Type.GetType("WMPLib.WindowsMediaPlayer, System.Windows.Extensions");
                    if (wmpType == null)
                    {
                        // Try to load the assembly
                        try
                        {
                            var assembly = System.Reflection.Assembly.Load("System.Windows.Extensions");
                            wmpType = assembly.GetType("WMPLib.WindowsMediaPlayer");
                        }
                        catch { }
                    }

                    if (wmpType != null)
                    {
                        dynamic player = Activator.CreateInstance(wmpType);
                        player.URL = audioPath;
                        player.controls.play();

                        // Wait for audio to finish (approximate)
                        System.Threading.Thread.Sleep(3000);
                        return;
                    }
                }
                catch { }

                // Alternative: Show that audio would play
                Console.WriteLine("[🔊] Voice: 'Hello! Welcome to the Cybersecurity Awareness Bot.'");
                Console.WriteLine("[🔊] Voice: 'I'm here to help you stay safe online in South Africa.'\n");
            }
            else
            {
                Console.WriteLine("[🔊] Voice: 'Hello! Welcome to the Cybersecurity Awareness Bot.'");
                Console.WriteLine("[🔊] Voice: 'I'm here to help you stay safe online in South Africa.'\n");
            }
        }

        public bool HasAudio()
        {
            return File.Exists(audioPath);
        }
    }
}