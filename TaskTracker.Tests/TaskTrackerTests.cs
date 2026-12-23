namespace TaskTracker.Tests
{
    // Simple tests for the most important parts of the app.
    // Each test follows the same 3 steps: Arrange (set up), Act (do the thing), Assert (check).
    [TestClass]
    public class TaskTrackerTests
    {
        // Small helper so each test does not repeat the same long line.
        private static TaskItem MakeTask(string id, string title, string assignee, DateTime dueDate)
        {
            return new TaskItem(id, title, assignee, dueDate, Priority.Medium);
        }

        [TestMethod]
        public void AddTask_NewTask_IsAddedToList()
        {
            TaskManager manager = new TaskManager();

            manager.AddTask(MakeTask("T001", "Write report", "Sabin", new DateTime(2026, 12, 20)));

            Assert.AreEqual(1, manager.Count);
            Assert.IsNotNull(manager.FindById("T001"));
        }

        [TestMethod]
        public void AddTask_DuplicateId_IsRejected()
        {
            TaskManager manager = new TaskManager();
            manager.AddTask(MakeTask("T001", "Write report", "Sabin", new DateTime(2026, 12, 20)));

            // Same ID in lower case should still count as a duplicate.
            Assert.ThrowsException<ArgumentException>(() =>
                manager.AddTask(MakeTask("t001", "Another task", "Priya", new DateTime(2026, 12, 21))));

            // The second task must not have been added.
            Assert.AreEqual(1, manager.Count);
        }

        [TestMethod]
        public void LinearSearch_PartOfTitle_FindsTask()
        {
            List<WorkItem> tasks = new List<WorkItem>
            {
                MakeTask("T001", "Write login page", "Aarav", new DateTime(2026, 12, 20)),
                MakeTask("T002", "Design database", "Priya", new DateTime(2026, 12, 21))
            };

            List<WorkItem> results = SearchSort.LinearSearch(tasks, "LOGIN");

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("T001", results[0].Id);
        }

        [TestMethod]
        public void BinarySearch_MissingId_ReturnsMinusOne()
        {
            List<WorkItem> tasks = new List<WorkItem>
            {
                MakeTask("T003", "Task three", "Sabin", new DateTime(2026, 12, 20)),
                MakeTask("T001", "Task one", "Sabin", new DateTime(2026, 12, 21)),
                MakeTask("T002", "Task two", "Sabin", new DateTime(2026, 12, 22))
            };
            List<WorkItem> sorted = SearchSort.SortById(tasks);

            int index = SearchSort.BinarySearchById(sorted, "T999");

            Assert.AreEqual(-1, index);
        }

        [TestMethod]
        public void BubbleSortByDueDate_MixedDates_EarliestFirst()
        {
            List<WorkItem> tasks = new List<WorkItem>
            {
                MakeTask("T001", "Late", "Sabin", new DateTime(2027, 1, 15)),
                MakeTask("T002", "Early", "Sabin", new DateTime(2026, 12, 10)),
                MakeTask("T003", "Middle", "Sabin", new DateTime(2026, 12, 25))
            };

            List<WorkItem> sorted = SearchSort.BubbleSortByDueDate(tasks);

            Assert.AreEqual("T002", sorted[0].Id);
            Assert.AreEqual("T003", sorted[1].Id);
            Assert.AreEqual("T001", sorted[2].Id);
            // Our bubble sort should agree with the built-in List.Sort.
            Assert.IsTrue(SearchSort.SameOrder(sorted, SearchSort.BuiltInSortByDueDate(tasks)));
        }

        [TestMethod]
        public void Json_SaveThenLoad_GivesSameTasks()
        {
            // Use a temporary file so the test never touches the real tasks.json.
            string path = Path.Combine(Path.GetTempPath(), "tasktracker_test_" + Guid.NewGuid() + ".json");
            List<WorkItem> original = new List<WorkItem>
            {
                MakeTask("T001", "Write report", "Sabin", new DateTime(2026, 12, 20)),
                new BugTask("B001", "Crash on save", "Priya", new DateTime(2026, 12, 22), Priority.High, 4)
            };
            original[0].Status = Status.InProgress;

            try
            {
                FileStorage storage = new FileStorage(path);
                storage.Save(original);
                List<WorkItem> loaded = storage.Load();

                Assert.AreEqual(2, loaded.Count);

                // The first one should still be a normal task with the same values.
                Assert.IsInstanceOfType(loaded[0], typeof(TaskItem));
                Assert.AreEqual("T001", loaded[0].Id);
                Assert.AreEqual("Write report", loaded[0].Title);
                Assert.AreEqual(new DateTime(2026, 12, 20), loaded[0].DueDate);
                Assert.AreEqual(Status.InProgress, loaded[0].Status);

                // The second one should come back as a BugTask, not a plain task,
                // and keep its severity.
                Assert.IsInstanceOfType(loaded[1], typeof(BugTask));
                BugTask bug = (BugTask)loaded[1];
                Assert.AreEqual(4, bug.Severity);
                Assert.AreEqual(Priority.High, bug.Priority);
            }
            finally
            {
                // Clean up even if an Assert fails.
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
