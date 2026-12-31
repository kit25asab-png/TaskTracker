namespace TaskTracker.Tests
{
    // App's menu methods are private, so we test them the way a user would:
    // give Run() some typed lines and check what it prints.
    [TestClass]
    public class AppTests
    {
        private string _folder = "";
        private string _oldFolder = "";
        private TextReader _oldInput = Console.In;
        private TextWriter _oldOutput = Console.Out;

        // App always uses "tasks.json" in the current folder, so each test gets
        // its own empty folder and never touches the real file.
        [TestInitialize]
        public void SetUp()
        {
            _oldFolder = Directory.GetCurrentDirectory();
            _oldInput = Console.In;
            _oldOutput = Console.Out;

            _folder = Path.Combine(Path.GetTempPath(), "tasktracker_app_" + Guid.NewGuid());
            Directory.CreateDirectory(_folder);
            Directory.SetCurrentDirectory(_folder);

            List<WorkItem> tasks = new List<WorkItem>
            {
                new TaskItem("T001", "Write login page", "Sabin", new DateTime(2026, 12, 20), Priority.Low),
                new BugTask("B001", "Crash on save", "Priya", new DateTime(2026, 12, 10), Priority.High, 4)
            };
            new FileStorage("tasks.json").Save(tasks);
        }

        // Put everything back, so other tests are not affected.
        [TestCleanup]
        public void CleanUp()
        {
            Console.SetIn(_oldInput);
            Console.SetOut(_oldOutput);
            Directory.SetCurrentDirectory(_oldFolder);
            Directory.Delete(_folder, true);
        }

        // Runs the app with the given lines typed in, and returns everything it printed.
        // "0" (Exit) is added at the end so the app always stops.
        private static string RunApp(params string[] lines)
        {
            Console.SetIn(new StringReader(string.Join("\n", lines) + "\n0\n"));
            StringWriter output = new StringWriter();
            Console.SetOut(output);

            App app = new App();
            app.Run();

            return output.ToString();
        }

        private static List<WorkItem> LoadSavedTasks()
        {
            return new FileStorage("tasks.json").Load();
        }

        [TestMethod]
        public void Run_Exit_SavesAndSaysGoodbye()
        {
            string output = RunApp();

            Assert.IsTrue(output.Contains("Saved 2 tasks."));
            Assert.IsTrue(output.Contains("Goodbye!"));
        }

        [TestMethod]
        public void AddTask_ValidTask_IsSaved()
        {
            string output = RunApp("1", "task", "T002", "Write tests", "Sabin", "2026-12-31", "3");

            Assert.IsTrue(output.Contains("Task T002 added."));
            List<WorkItem> saved = LoadSavedTasks();
            Assert.AreEqual(3, saved.Count);
            Assert.AreEqual("Write tests", saved[2].Title);
            Assert.AreEqual(Priority.High, saved[2].Priority);
        }

        [TestMethod]
        public void AddTask_WrongInput_AsksAgain()
        {
            // Every answer is wrong the first time and right the second time.
            string output = RunApp("1", "meeting", "bug", "t001", "B002", "", "Broken link", "Priya",
                                   "31/12/2026", "2026-12-31", "abc", "9", "99999999999", "2", "6", "5");

            Assert.IsTrue(output.Contains("Please type task or bug."));
            Assert.IsTrue(output.Contains("ID T001 is already used"));
            Assert.IsTrue(output.Contains("This cannot be empty"));
            Assert.IsTrue(output.Contains("Please use the format yyyy-MM-dd"));
            Assert.IsTrue(output.Contains("That is not a number"));
            Assert.IsTrue(output.Contains("Please enter a number from 1 to 3."));
            Assert.IsTrue(output.Contains("That number is too big"));
            Assert.IsTrue(output.Contains("Please enter a number from 1 to 5."));
            Assert.IsTrue(output.Contains("Task B002 added."));
        }

        [TestMethod]
        public void ViewAll_ShowsTasksAndBugs()
        {
            string output = RunApp("2");

            Assert.IsTrue(output.Contains("[Task] T001"));
            Assert.IsTrue(output.Contains("[Bug]  B001"));
        }

        [TestMethod]
        public void ChangeStatus_KnownId_IsSaved()
        {
            string output = RunApp("3", "T001", "2");

            Assert.IsTrue(output.Contains("Status updated."));
            Assert.AreEqual(Status.InProgress, LoadSavedTasks()[0].Status);
        }

        [TestMethod]
        public void Search_ById_KnownAndUnknown()
        {
            string output = RunApp("5", "2", "b001", "5", "2", "T999");

            Assert.IsTrue(output.Contains("B001 - Crash on save"));
            Assert.IsTrue(output.Contains("No task found with ID T999"));
        }

        [TestMethod]
        public void Sort_ByDueDateAndPriority_ShowsRightOrder()
        {
            // B001 is earlier and has a higher priority, so it is first both times.
            string byDate = RunApp("6", "1");
            string byPriority = RunApp("6", "2");

            Assert.IsTrue(byDate.IndexOf("B001") < byDate.IndexOf("T001"));
            Assert.IsTrue(byPriority.IndexOf("B001") < byPriority.IndexOf("T001"));
            Assert.IsTrue(byDate.Contains("same order: Yes"));
            Assert.IsTrue(byPriority.Contains("same order: Yes"));
        }
    }
}
