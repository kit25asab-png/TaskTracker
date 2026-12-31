namespace TaskTracker.Tests
{
    [TestClass]
    public class TaskItemTests
    {
        [TestMethod]
        public void GetSummary_ShowsTaskDetails()
        {
            TaskItem task = new TaskItem("T001", "Write report", "Sabin", new DateTime(2026, 12, 20), Priority.Low);

            string summary = task.GetSummary();

            Assert.AreEqual("[Task] T001 - Write report | Due: 2026-12-20 | Priority: Low | Status: ToDo | Assignee: Sabin", summary);
        }
    }
}
