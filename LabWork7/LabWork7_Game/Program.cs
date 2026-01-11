using System;
using System.IO;
using System.Text;

namespace LabWork7_Game
{
    public class Program
    {
        private static readonly string RecordsFile = Path.Combine(Directory.GetCurrentDirectory(), "records.txt");
        private static readonly string BestScoreFile = Path.Combine(Directory.GetCurrentDirectory(), "best_score.txt");

        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            CheckFilesExist();

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        NewGame();
                        break;
                    case "2":
                        ShowResults();
                        break;
                    case "3":
                        ShowRecord();
                        break;
                    case "4":
                        ExitGame();
                        return;
                    default:
                        ShowError("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("=== GAME MENU ===");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("1. Start Game");
            Console.WriteLine("2. Show Results");
            Console.WriteLine("3. Show Record");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("4. Exit");

            Console.ResetColor();
            Console.Write("\nSelect option: ");
        }

        static void NewGame()
        {
            Console.Clear();

            string playerName = GetPlayerName();

            int secretNumber = rnd.Next(1, 101);
            int attempts = 0;

            Console.WriteLine("\n🎮 New Game Started!");
            Console.WriteLine("Guess a number between 1 and 100\n");

            while (true)
            {
                Console.Write("Your guess: ");
                if (!int.TryParse(Console.ReadLine(), out int guess))
                {
                    ShowError("Enter a valid number!");
                    continue;
                }

                attempts++;

                if (guess < secretNumber)
                    Console.WriteLine("⬆ Too low!");
                else if (guess > secretNumber)
                    Console.WriteLine("⬇ Too high!");
                else
                {
                    Console.WriteLine($"\n🎉 Correct! Attempts: {attempts}");
                    break;
                }
            }

            SaveResult(playerName, attempts);
            Pause();
        }

        static void ShowResults()
        {
            Console.Clear();
            Console.WriteLine("📊 GAME RESULTS\n");

            if (IsFileEmpty(RecordsFile))
            {
                Console.WriteLine("No games played yet.");
                Pause();
                return;
            }

            string[] lines = File.ReadAllLines(RecordsFile);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }

            Pause();
        }

        static void ShowRecord()
        {
            Console.Clear();
            Console.WriteLine("🏆 BEST SCORE\n");

            if (IsFileEmpty(BestScoreFile))
            {
                Console.WriteLine("No record yet.");
            }
            else
            {
                Console.WriteLine(File.ReadAllText(BestScoreFile));
            }

            Pause();
        }

        static string GetPlayerName()
        {
            Console.Write("Enter player name: ");
            string name = Console.ReadLine();

            return string.IsNullOrWhiteSpace(name) ? "Unknown" : name.Trim();
        }

        static void SaveResult(string playerName, int attempts)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string recordLine = $"{playerName} | {attempts} | {date}";

            File.AppendAllText(RecordsFile, recordLine + Environment.NewLine);

            UpdateBestScore(recordLine, attempts);
        }

        static void UpdateBestScore(string newRecordLine, int newAttempts)
        {
            if (IsFileEmpty(BestScoreFile))
            {
                File.WriteAllText(BestScoreFile, newRecordLine);
                Console.WriteLine("🏆 New best score!");
                return;
            }

            string existing = File.ReadAllText(BestScoreFile);
            string[] parts = existing.Split('|');

            if (parts.Length < 3)
            {
                File.WriteAllText(BestScoreFile, newRecordLine);
                Console.WriteLine("🏆 Best score fixed!");
                return;
            }

            int.TryParse(parts[1].Trim(), out int bestAttempts);

            if (newAttempts < bestAttempts)
            {
                File.WriteAllText(BestScoreFile, newRecordLine);
                Console.WriteLine("🏆 New best score!");
            }
        }

        static void CheckFilesExist()
        {
            if (!File.Exists(RecordsFile))
                File.Create(RecordsFile).Close();

            if (!File.Exists(BestScoreFile))
                File.Create(BestScoreFile).Close();
        }

        static bool IsFileEmpty(string path)
        {
            return new FileInfo(path).Length == 0;
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ " + message);
            Console.ResetColor();
        }

        static void ExitGame()
        {
            Console.Clear();
            Console.WriteLine("👋 Exiting the game. Goodbye!");
        }
    }

}
