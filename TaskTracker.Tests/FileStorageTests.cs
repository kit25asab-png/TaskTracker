namespace TaskTracker.Tests
{
    // A normal save and load is tested in TaskTrackerTests.cs.
    // These tests are mostly about files that are missing or broken.
    [TestClass]
    public class FileStorageTests
    {
        private string _path = "";

        // Runs before each test: a new file name, so tests never share a file.
        [TestInitialize]
        public void SetUp()
        {
            _path = Path.Combine(Path.GetTempPath(), "tasktracker_test_" + Guid.NewGuid() + ".json");
        }

        // Runs after each test, even if it failed.
        [TestCleanup]
        public void CleanUp()
        {
            File.Delete(_path);
            File.Delete(_path + ".broken");
        }

        [TestMethod]
        public void Save_WritesTypeAndEnumsAsWords()
        {
            List<WorkItem> tasks = new List<WorkItem>
            {
                new BugTask("B001", "Crash", "Priya", new DateTime(2026, 12, 22), Priority.High, 4)
            };

            bool saved = new FileStorage(_path).Save(tasks);

            string json = File.ReadAllText(_path);
            Assert.IsTrue(saved);
            Assert.IsTrue(json.Contains("\"Type\": \"bug\""));
            Assert.IsTrue(json.Contains("\"Priority\": \"High\""));
        }

        [TestMethod]
        public void Load_MissingFile_GivesEmptyList()
        {
            Assert.AreEqual(0, new FileStorage(_path).Load().Count);
        }

        [TestMethod]
        public void Load_BrokenJson_GivesEmptyListAndKeepsCopy()
        {
            string brokenJson = "[ { \"Type\": \"task\", ";
            File.WriteAllText(_path, brokenJson);
            FileStorage storage = new FileStorage(_path);

            List<WorkItem> tasks = storage.Load();
            // The app saves on exit. This used to wipe the user's file for good.
            storage.Save(tasks);

            Assert.AreEqual(0, tasks.Count);
            Assert.AreEqual(brokenJson, File.ReadAllText(_path + ".broken"));
        }

        [TestMethod]
        public void Load_InvalidSeverity_GivesEmptyList()
        {
            // Correct JSON, but 9 is not an allowed severity.
            File.WriteAllText(_path, "[ { \"Type\": \"bug\", \"Severity\": 9, \"Id\": \"B001\", \"Title\": \"Crash\", \"Assignee\": \"Priya\" } ]");

            Assert.AreEqual(0, new FileStorage(_path).Load().Count);
        }
    }
}
