namespace TaskTracker
{
    // App runs the menu and talks to the user.
    // It does not store tasks itself - it asks TaskManager and FileStorage to do that,
    // so each class has one clear job.
    public class App
    {
        private const string DataFile = "tasks.json";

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
                    case "6":
                    case "7":
                        // Search, sort and report are built in Phase 5 and 6.
                        Console.WriteLine("Coming soon.");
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
            Console.Write("Type (task/bug): ");
            string type = Console.ReadLine() ?? "";

            Console.Write("ID (e.g. T001): ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Assignee: ");
            string assignee = Console.ReadLine() ?? "";

            Console.Write("Due date (yyyy-MM-dd): ");
            DateTime dueDate = DateTime.Parse(Console.ReadLine() ?? "");

            Console.Write("Priority (1 = Low, 2 = Medium, 3 = High): ");
            Priority priority = (Priority)int.Parse(Console.ReadLine() ?? "");

            // Only bugs have a severity, so only ask for it when it is a bug.
            int severity = 1;
            if (type.Trim().ToLower() == "bug")
            {
                Console.Write("Severity (1 to 5): ");
                severity = int.Parse(Console.ReadLine() ?? "");
            }

            // The factory decides whether to make a TaskItem or a BugTask.
            WorkItem task = TaskFactory.CreateTask(type, id, title, assignee, dueDate, priority, severity);
            _manager.AddTask(task);
            Console.WriteLine("Task " + task.Id + " added.");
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
            Console.Write("ID of the task: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("New status (1 = ToDo, 2 = InProgress, 3 = Done): ");
            int number = int.Parse(Console.ReadLine() ?? "");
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
            Console.Write("ID of the task to delete: ");
            string id = Console.ReadLine() ?? "";

            if (_manager.DeleteTask(id))
            {
                Console.WriteLine("Task deleted.");
            }
            else
            {
                Console.WriteLine("No task found with ID " + id);
            }
        }

        private void SaveTasks()
        {
            if (_storage.Save(_manager.GetAll()))
            {
                Console.WriteLine("Saved " + _manager.Count + " tasks.");
            }
        }
    }
}
