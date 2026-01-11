    namespace LabWork7
{
    internal class Program
    {
        //static void Main(string[] args)
        //{
        //    #region 1
        //    File.Create("data.txt").Close();
        //    File.AppendAllText("data.txt", "Nihat" +"\n");
        //    Console.WriteLine(File.ReadAllText("data.txt"));
        //    #endregion
        //    #region 2
        //    for (int i = 1; i <= 3; i++)
        //    {
        //        Console.WriteLine($"{i} - ci Setri daxil edin: ");
        //        string input = Console.ReadLine();
        //        File.AppendAllText("data.txt", input+"\n");
        //    }
        //    Console.WriteLine(File.ReadAllText("data.txt"));
        //    int k = File.ReadLines("data.txt").Count();
        //    Console.WriteLine($"setir sayi: {k}");
        //    #endregion
        //    #region 3
        //    Console.WriteLine(File.ReadAllText("data.txt").ToUpper());
        //    int s = 0;
        //    foreach (string item in File.ReadAllLines("data.txt"))
        //    {
        //        if (item.Contains("salam"))
        //        {
        //            s++;
        //        }
        //    }
        //    Console.WriteLine($"{s} sayda salam tapildi");
        //    #endregion
           
        //}
        static void Main()
        {
            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;

                    case "2":
                        ViewAll();
                        break;

                    case "3":
                        Search();
                        break;

                    case "0":
                        Console.WriteLine("Bye 👋");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("====== TO DO LIST ======\n");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Search Task");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect option: ");
        }

        static void AddTask()
        {
            Console.Clear();
            Console.WriteLine("=== ADD TASK ===\n");

            Console.Write("Enter task title: ");
            string title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Task title cannot be empty!");
                return;
            }

            File.AppendAllLines("tasks.txt", [title]);

            Console.WriteLine("\nTask added successfully ✔");
        }

        static void ViewAll()
        {
            Console.Clear();
            Console.WriteLine("=== ALL TASKS ===\n");

            if (!File.Exists("tasks.txt"))
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            var tasks = File.ReadAllLines("tasks.txt");

            if (tasks.Length == 0)
            {
                Console.WriteLine("Task list is empty.");
                return;
            }

            int index = 1;
            foreach (string task in tasks)
            {
                Console.WriteLine($"{index}. {task}");
                index++;
            }
        }


        static void Search()
        {
            Console.Clear();
            Console.WriteLine("=== SEARCH TASK ===\n");

            if (!File.Exists("tasks.txt"))
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            Console.Write("Enter keyword to search: ");
            string keyword = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("Search keyword cannot be empty!");
                return;
            }

            var tasks = File.ReadAllLines("tasks.txt");
            bool found = false;

            foreach (string task in tasks)
            {
                if (task.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("- " + task);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching task found.");
            }
        }

    }
}
