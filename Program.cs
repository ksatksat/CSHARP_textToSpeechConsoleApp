using System;
using System.IO;
using System.Speech.Synthesis;
using System.Collections.Generic;
using System.Linq;

namespace TextToSpeechApp
{
    class Program
    {
        static SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        static bool isSpeaking = false;

        static void Main(string[] args)
        {
            // Fix Cyrillic (and all Unicode) in Windows console
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            // Tell the Windows console host to use UTF-8 code page (65001)
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    var p = new System.Diagnostics.Process
                    {
                        StartInfo = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c chcp 65001 >nul")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false
                        }
                    };
                    p.Start();
                    p.WaitForExit();
                }
                catch { /* ignore */ }
            }
            PrintBanner();

            synthesizer.SpeakStarted += (s, e) => isSpeaking = true;
            synthesizer.SpeakCompleted += (s, e) => { isSpeaking = false; Console.WriteLine("\n[✓] Done speaking.\n"); };

            // If text was passed as a command-line argument, speak it and exit
            if (args.Length > 0)
            {
                string cliText = string.Join(" ", args);
                Speak(cliText);
                return;
            }

            // Interactive mode
            RunInteractiveMenu();
        }

        static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║        Text-to-Speech App  v1.0          ║");
            Console.WriteLine("║   Powered by Windows SAPI (offline)      ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void RunInteractiveMenu()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("─── MENU ───────────────────────────────────");
                Console.ResetColor();
                Console.WriteLine("  [1] Speak text");
                Console.WriteLine("  [2] Speak text and save to WAV file");
                Console.WriteLine("  [3] Read text from a .txt file");
                Console.WriteLine("  [4] Change voice");
                Console.WriteLine("  [5] Change speed & volume");
                Console.WriteLine("  [6] List available voices");
                Console.WriteLine("  [7] Stop speaking");
                Console.WriteLine("  [Q] Quit");
                Console.WriteLine();
                Console.Write("Choose an option: ");

                var key = Console.ReadLine()?.Trim().ToUpper();
                Console.WriteLine();

                switch (key)
                {
                    case "1": MenuSpeak(); break;
                    case "2": MenuSpeakToFile(); break;
                    case "3": MenuReadFile(); break;
                    case "4": MenuChangeVoice(); break;
                    case "5": MenuChangeSettings(); break;
                    case "6": ListVoices(); break;
                    case "7": StopSpeaking(); break;
                    case "Q": Quit(); return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option. Try again.\n");
                        Console.ResetColor();
                        break;
                }
            }
        }

        // ── Menu Handlers ──────────────────────────────────────────────────

        static void MenuSpeak()
        {
            Console.Write("Enter text to speak (or press Enter to type multi-line, end with '##'):\n> ");
            string? firstLine = Console.ReadLine();

            string text;
            if (string.IsNullOrWhiteSpace(firstLine))
            {
                text = ReadMultiLine();
            }
            else
            {
                text = firstLine;
            }

            if (!string.IsNullOrWhiteSpace(text))
                Speak(text);
        }

        static void MenuSpeakToFile()
        {
            Console.Write("Enter text to speak:\n> ");
            string? text = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(text)) { Console.WriteLine("No text entered.\n"); return; }

            Console.Write("Enter output WAV filename (default: output.wav): ");
            string? filename = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(filename)) filename = "output.wav";
            if (!filename.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                filename += ".wav";

            SpeakToFile(text, filename);
        }

        static void MenuReadFile()
        {
            Console.Write("Enter path to .txt file: ");
            string? path = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(path)) { Console.WriteLine("No path entered.\n"); return; }

            if (!File.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"File not found: {path}\n");
                Console.ResetColor();
                return;
            }

            string text = File.ReadAllText(path);
            Console.WriteLine($"[→] Read {text.Length} characters from file. Speaking...\n");
            Speak(text);
        }

        static void MenuChangeVoice()
        {
            var voices = synthesizer.GetInstalledVoices()
                                    .Where(v => v.Enabled)
                                    .ToList();

            if (voices.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No voices found. Install additional TTS voices via Windows Settings.\n");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Available voices:");
            for (int i = 0; i < voices.Count; i++)
            {
                var info = voices[i].VoiceInfo;
                string current = info.Name == synthesizer.Voice.Name ? " ← current" : "";
                Console.WriteLine($"  [{i + 1}] {info.Name}  ({info.Culture.Name}, {info.Gender}){current}");
            }
            Console.Write("\nSelect voice number: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= voices.Count)
            {
                synthesizer.SelectVoice(voices[idx - 1].VoiceInfo.Name);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Voice set to: {voices[idx - 1].VoiceInfo.Name}\n");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Invalid selection.\n");
            }
        }

        static void MenuChangeSettings()
        {
            Console.WriteLine($"Current rate:   {synthesizer.Rate}   (range: -10 to 10, default 0)");
            Console.WriteLine($"Current volume: {synthesizer.Volume} (range: 0 to 100, default 100)");

            Console.Write("New rate   (press Enter to keep): ");
            string? rateStr = Console.ReadLine();
            if (int.TryParse(rateStr, out int rate))
            {
                synthesizer.Rate = Math.Clamp(rate, -10, 10);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Rate set to {synthesizer.Rate}");
                Console.ResetColor();
            }

            Console.Write("New volume (press Enter to keep): ");
            string? volStr = Console.ReadLine();
            if (int.TryParse(volStr, out int vol))
            {
                synthesizer.Volume = Math.Clamp(vol, 0, 100);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Volume set to {synthesizer.Volume}\n");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine();
            }
        }

        static void ListVoices()
        {
            var voices = synthesizer.GetInstalledVoices().Where(v => v.Enabled).ToList();
            if (voices.Count == 0)
            {
                Console.WriteLine("No voices installed.\n");
                return;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"Name",-40} {"Culture",-10} {"Gender",-8} {"Age"}");
            Console.WriteLine(new string('─', 70));
            Console.ResetColor();
            foreach (var v in voices)
            {
                var info = v.VoiceInfo;
                string current = info.Name == synthesizer.Voice.Name ? " ◄" : "";
                Console.WriteLine($"{info.Name,-40} {info.Culture.Name,-10} {info.Gender,-8} {info.Age}{current}");
            }
            Console.WriteLine();
        }

        static void StopSpeaking()
        {
            synthesizer.SpeakAsyncCancelAll();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Speech stopped.\n");
            Console.ResetColor();
        }

        static void Quit()
        {
            synthesizer.SpeakAsyncCancelAll();
            synthesizer.Dispose();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Goodbye!\n");
            Console.ResetColor();
        }

        // ── Core Helpers ───────────────────────────────────────────────────

        static void Speak(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[♪] Speaking: \"{Truncate(text, 80)}\"");
            Console.ResetColor();
            synthesizer.SpeakAsync(text);

            // Wait for completion (blocks until done)
            while (isSpeaking)
                System.Threading.Thread.Sleep(100);
        }

        static void SpeakToFile(string text, string filename)
        {
            try
            {
                synthesizer.SetOutputToWaveFile(filename);
                synthesizer.Speak(text);
                synthesizer.SetOutputToDefaultAudioDevice();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[✓] Saved to: {Path.GetFullPath(filename)}\n");
                Console.ResetColor();

                // Now also play it
                Console.Write("Play the file now? (Y/n): ");
                var choice = Console.ReadLine()?.Trim().ToUpper();
                if (choice != "N")
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filename,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                synthesizer.SetOutputToDefaultAudioDevice();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error saving file: {ex.Message}\n");
                Console.ResetColor();
            }
        }

        static string ReadMultiLine()
        {
            Console.WriteLine("(Enter text below, type ## on a new line when done)");
            var lines = new List<string>();
            while (true)
            {
                string? line = Console.ReadLine();
                if (line == "##") break;
                if (line != null) lines.Add(line);
            }
            return string.Join("\n", lines);
        }

        static string Truncate(string s, int max)
            => s.Length <= max ? s : s[..max] + "…";
    }
}