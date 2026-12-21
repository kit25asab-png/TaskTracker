using System.Globalization;

namespace TaskTracker
{
    // App runs the menu and talks to the user.
    // It does not store tasks itself - it asks TaskManager and FileStorage to do that,
    // so each class has one clear job.
    public class App
    {
        private const string DataFile = "tasks.json";

        private const string ReportFile = "report.txt";

        private readonly FileStorage _storage;
        private readonly TaskManager _manager;

        public App()
        {
            _storage = new FileStorage(DataFile);
            // Load saved tasks at the start (FileStorage gives an empty list if there is no file).
            _manager = new TaskManager(_storage.Load());
        }

        public void Run()
        {
            Logger.Instance.Info("App started");
            Console.WriteLine("=== Task & Project Tracker ===");

            bool running = true;
            while (running)
            {
                ShowMenu();
                Console.Write("Choose an option: ");
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        ViewAll();
                        break;
                    case "3":
                        ChangeStatus();
                        break;
                    case "4":
                        DeleteTask();
                        break;
                    case "5":
                        Search();
                        break;
                    case "6":
                        Sort();
                        break;
                    case "7":
                        ExportReport();
                        break;
                    case "8":
                        SaveTasks();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Please choose a number from the menu.");
                        break;
                }
            }

            // Save automatically on exit so the user does not lose work.
            SaveTasks();
            Logger.Instance.Info("App closed");
            Console.WriteLine("Goodbye!");
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1 Add task      2 View all      3 Change status");
            Console.WriteLine("4 Delete task   5 Search        6 Sort");
            Console.WriteLine("7 Export report 8 Save          0 Exit (saves automatically)");
        }

        private void AddTask()
        {
            string type = ReadType();
            string id = ReadNewId();
            string title = ReadText("Title: ");
            string assignee = ReadText("Assignee: ");
            DateTime dueDate = ReadDate("Due date (yyyy-MM-dd): ");
            Priority priority = (Priority)ReadNumber("Priority (1 = Low, 2 = Medium, 3 = High): ", 1, 3);

            // Only bugs have a severity, so only ask for it when it is a bug.
            int severity = 1;
            if (type == "bug")
            {
                severity = ReadNumber("Severity (1 to 5): ", 1, 5);
            }

            try
            {
                // The factory decides whether to make a TaskItem or a BugTask.
                WorkItem task = TaskFactory.CreateTask(type, id, title, assignee, dueDate, priority, severity);
                _manager.AddTask(task);
                Console.WriteLine("Task " + task.Id + " added.");
            }
            catch (ArgumentException ex)
            {
                // Safety net: the checks above should stop bad values, but if one gets
                // through (for example a duplicate ID) we show it instead of crashing.
                Console.WriteLine("Task not added: " + ex.Message);
                Logger.Instance.Error("Add task failed: " + ex.Message);
            }
        }

        private void ViewAll()
        {
            if (_manager.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
                return;
            }

            // Each task prints its own summary - TaskItem and BugTask look different (polymorphism).
            foreach (WorkItem task in _manager.GetAll())
            {
                Console.WriteLine(task.GetSummary());
            }
        }

        private void ChangeStatus()
        {
            string id = ReadText("ID of the task: ");
            int number = ReadNumber("New status (1 = ToDo, 2 = InProgress, 3 = Done): ", 1, 3);
            // Our Status enum starts at 0 (ToDo), so take 1 away from the menu number.
            Status newStatus = (Status)(number - 1);

            if (_manager.ChangeStatus(id, newStatus))
            {
                Console.WriteLine("Status updated.");
            }
            else
            {
                Console.WriteLine("No task found with ID " + id);
            }
        }

        private void DeleteTask()
        {
            string id = ReadText("ID of the task to delete: ");

            if (_manager.DeleteTask(id))
            {
                Console.WriteLine("Task deleted.");
            }
            else
            {
                Console.WriteLine("No task found with ID " + id);
            }
        }

        private void Search()
        {
            int choice = ReadNumber("Search by: 1 = title or assignee, 2 = exact ID: ", 1, 2);

            if (choice == 1)
            {
                string text = ReadText("Text to search for: ");
                List<WorkItem> results = SearchSort.LinearSearch(_manager.GetAll(), text);
                Logger.Instance.Info("Linear search for '" + text + "' found " + results.Count + " tasks");

                if (results.Count == 0)
                {
                    Console.WriteLine("No tasks found.");
                }
                foreach (WorkItem task in results)
                {
                    Console.WriteLine(task.GetSummary());
                }
            }
            else
            {
                string id = ReadText("ID to find: ");
                // Sort first, because binary search needs a sorted list.
                List<WorkItem> sorted = SearchSort.SortById(_manager.GetAll());
                int index = SearchSort.BinarySearchById(sorted, id);
                Logger.Instance.Info("Binary search for ID " + id.ToUpper() + (index == -1 ? " found nothing" : " found a task"));

                if (index == -1)
                {
                    Console.WriteLine("No task found with ID " + id);
                }
                else
                {
                    Console.WriteLine(sorted[index].GetSummary());
                }
            }
        }

        private void Sort()
        {
            if (_manager.Count == 0)
            {
                Console.WriteLine("No tasks to sort.");
                return;
            }

            int choice = ReadNumber("Sort by: 1 = due date, 2 = priority: ", 1, 2);
            List<WorkItem> sorted;
            List<WorkItem> builtInSorted;

            if (choice == 1)
            {
                sorted = SearchSort.BubbleSortByDueDate(_manager.GetAll());
                builtInSorted = SearchSort.BuiltInSortByDueDate(_manager.GetAll());
                Console.WriteLine("Tasks by due date (earliest first):");
            }
            else
            {
                sorted = SearchSort.BubbleSortByPriority(_manager.GetAll());
                builtInSorted = SearchSort.BuiltInSortByPriority(_manager.GetAll());
                Console.WriteLine("Tasks by priority (High first):");
            }

            foreach (WorkItem task in sorted)
            {
                Console.WriteLine(task.GetSummary());
            }

            // Show that our bubble sort and the built-in List.Sort agree.
            bool same = SearchSort.SameOrder(sorted, builtInSorted);
            Console.WriteLine();
            Console.WriteLine("Bubble sort and built-in List.Sort give the same order: " + (same ? "Yes" : "No"));

            string sortName = choice == 1 ? "due date" : "priority";
            Logger.Instance.Info("Tasks sorted by " + sortName + ", bubble sort matches List.Sort: " + (same ? "Yes" : "No"));
        }

        private void ExportReport()
        {
            ReportWriter writer = new ReportWriter(ReportFile);
            if (writer.WriteReport(_manager.GetAll()))
            {
                Console.WriteLine("Report saved to " + ReportFile);
            }
        }

        private void SaveTasks()
        {
            if (_storage.Save(_manager.GetAll()))
            {
                Console.WriteLine("Saved " + _manager.Count + " tasks.");
            }
        }

        // ---------- Input helpers ----------
        // Each helper keeps asking until the input is valid,
        // so a typo never crashes the app - the user just tries again.

        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input != "")
                {
                    return input;
                }
                Console.WriteLine("This cannot be empty, please try again.");
            }
        }

        private int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                try
                {
                    int number = int.Parse(input);
                    if (number >= min && number <= max)
                    {
                        return number;
                    }
                    Console.WriteLine("Please enter a number from " + min + " to " + max + ".");
                }
                catch (FormatException)
                {
                    // For example "abc" or "two".
                    Console.WriteLine("That is not a number, please try again.");
                }
                catch (OverflowException)
                {
                    // For example 99999999999, too big for an int.
                    Console.WriteLine("That number is too big, please try again.");
                }
            }
        }

        private DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                try
                {
                    // ParseExact only accepts yyyy-MM-dd, so "12/06/2026" (which could mean
                    // two different dates) is rejected instead of guessed.
                    return DateTime.ParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please use the format yyyy-MM-dd, for example 2026-12-20.");
                }
            }
        }

        private string ReadType()
        {
            while (true)
            {
                string type = ReadText("Type (task/bug): ").ToLower();
                if (type == "task" || type == "bug")
                {
                    return type;
                }
                Console.WriteLine("Please type task or bug.");
            }
        }

        // Asks for an ID until the user gives one that is not already used.
        // Checked here so the user does not type every field first and only then find out.
        private string ReadNewId()
        {
            while (true)
            {
                string id = ReadText("ID (e.g. T001): ");
                if (!_manager.IdExists(id))
                {
                    return id;
                }
                Console.WriteLine("ID " + id.ToUpper() + " is already used, please choose another one.");
            }
        }
    }
}
