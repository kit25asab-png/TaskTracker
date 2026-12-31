namespace TaskTracker.Tests
{
    // WorkItem is abstract, so we test its shared code through a TaskItem.
    [TestClass]
    public class WorkItemTests
    {
        private static TaskItem MakeTask()
        {
            return new TaskItem("T001", "Write report", "Sabin", new DateTime(2026, 12, 20), Priority.High);
        }

        [TestMethod]
        public void Status_NewTask_StartsAsToDo()
        {
            Assert.AreEqual(Status.ToDo, MakeTask().Status);
        }

        [TestMethod]
        public void Id_LowerCaseWithSpaces_IsCleaned()
        {
            TaskItem task = MakeTask();

            task.Id = "  t005 ";

            Assert.AreEqual("T005", task.Id);
        }

        [TestMethod]
        public void Id_Empty_IsRejected()
        {
            TaskItem task = MakeTask();

            Assert.ThrowsException<ArgumentException>(() => task.Id = "");
            // The old value must still be there.
            Assert.AreEqual("T001", task.Id);
        }

        [TestMethod]
        public void Title_OnlySpaces_IsRejected()
        {
            TaskItem task = MakeTask();

            Assert.ThrowsException<ArgumentException>(() => task.Title = "   ");
        }

        [TestMethod]
        public void Assignee_Empty_IsRejected()
        {
            TaskItem task = MakeTask();

            Assert.ThrowsException<ArgumentException>(() => task.Assignee = "");
        }

        [TestMethod]
        public void GetReportLine_ShowsAllDetails()
        {
            // Stored as the interface, because this is how ReportWriter uses it.
            IReportable item = MakeTask();

            Assert.AreEqual("T001 | Write report | Due 2026-12-20 | High | ToDo | Sabin", item.GetReportLine());
        }
    }
}
