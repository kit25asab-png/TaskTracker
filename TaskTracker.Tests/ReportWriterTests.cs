namespace TaskTracker.Tests
{
    [TestClass]
    public class ReportWriterTests
    {
        private string _path = "";

        [TestInitialize]
        public void SetUp()
        {
            _path = Path.Combine(Path.GetTempPath(), "tasktracker_report_" + Guid.NewGuid() + ".txt");
        }

        [TestCleanup]
        public void CleanUp()
        {
            File.Delete(_path);
        }

        // Dates are counted from today, so the tests still work on any day.
        private static TaskItem MakeTask(string id, int daysFromToday)
        {
            return new TaskItem(id, "Some work", "Sabin", DateTime.Today.AddDays(daysFromToday), Priority.Medium);
        }

        [TestMethod]
        public void WriteReport_PutsTasksInTheRightSection()
        {
            List<WorkItem> tasks = new List<WorkItem>
            {
                MakeTask("LATE", -1),
                MakeTask("TODAY", 0),
                MakeTask("DAY7", 7),
                MakeTask("DAY8", 8)
            };

            bool written = new ReportWriter(_path).WriteReport(tasks);

            // Split the report at the second heading, so we can check each half.
            string report = File.ReadAllText(_path);
            int split = report.IndexOf("DUE IN THE NEXT 7 DAYS");
            string overdue = report.Substring(0, split);
            string upcoming = report.Substring(split);

            Assert.IsTrue(written);
            Assert.IsTrue(overdue.Contains("LATE |"));
            Assert.IsFalse(overdue.Contains("TODAY |"));
            Assert.IsTrue(upcoming.Contains("TODAY |"));
            Assert.IsTrue(upcoming.Contains("DAY7 |"));
            // 8 days away is too late for this report.
            Assert.IsFalse(report.Contains("DAY8 |"));
        }

        [TestMethod]
        public void WriteReport_DoneTask_IsLeftOut()
        {
            TaskItem task = MakeTask("T001", -3);
            task.Status = Status.Done;

            new ReportWriter(_path).WriteReport(new List<WorkItem> { task });

            Assert.IsFalse(File.ReadAllText(_path).Contains("T001"));
        }
    }
}
