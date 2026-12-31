namespace TaskTracker.Tests
{
    [TestClass]
    public class TaskFactoryTests
    {
        private static WorkItem Create(string type)
        {
            return TaskFactory.CreateTask(type, "X001", "Some work", "Sabin", new DateTime(2026, 12, 20), Priority.Medium, 3);
        }

        [TestMethod]
        public void CreateTask_Task_GivesTaskItem()
        {
            WorkItem item = Create("task");

            Assert.IsInstanceOfType(item, typeof(TaskItem));
            Assert.AreEqual("X001", item.Id);
        }

        [TestMethod]
        public void CreateTask_Bug_GivesBugTaskWithSeverity()
        {
            WorkItem item = Create("bug");

            Assert.IsInstanceOfType(item, typeof(BugTask));
            Assert.AreEqual(3, ((BugTask)item).Severity);
        }

        [TestMethod]
        public void CreateTask_UnknownType_IsRejected()
        {
            Assert.ThrowsException<ArgumentException>(() => Create("meeting"));
        }
    }
}
