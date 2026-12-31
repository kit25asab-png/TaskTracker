namespace TaskTracker.Tests
{
    // Adding a task and rejecting a duplicate ID are tested in TaskTrackerTests.cs.
    [TestClass]
    public class TaskManagerTests
    {
        private static TaskItem MakeTask(string id)
        {
            return new TaskItem(id, "Write report", "Sabin", new DateTime(2026, 12, 20), Priority.Medium);
        }

        // A manager that already has T001 and T002 in it.
        private static TaskManager MakeManager()
        {
            return new TaskManager(new List<WorkItem> { MakeTask("T001"), MakeTask("T002") });
        }

        [TestMethod]
        public void GetAll_ChangingTheResult_DoesNotChangeTheManager()
        {
            TaskManager manager = MakeManager();

            // GetAll gives a copy, so clearing it must not delete our real tasks.
            manager.GetAll().Clear();

            Assert.AreEqual(2, manager.Count);
        }

        [TestMethod]
        public void FindById_LowerCaseWithSpaces_FindsTask()
        {
            WorkItem? task = MakeManager().FindById(" t002 ");

            Assert.IsNotNull(task);
            Assert.AreEqual("T002", task.Id);
        }

        [TestMethod]
        public void ChangeStatus_KnownId_ChangesOnlyThatTask()
        {
            TaskManager manager = MakeManager();

            bool changed = manager.ChangeStatus("T001", Status.Done);

            Assert.IsTrue(changed);
            Assert.AreEqual(Status.Done, manager.GetAll()[0].Status);
            Assert.AreEqual(Status.ToDo, manager.GetAll()[1].Status);
        }

        [TestMethod]
        public void ChangeStatus_UnknownId_ReturnsFalse()
        {
            Assert.IsFalse(MakeManager().ChangeStatus("T999", Status.Done));
        }

        [TestMethod]
        public void DeleteTask_KnownId_RemovesOnlyThatTask()
        {
            TaskManager manager = MakeManager();

            bool deleted = manager.DeleteTask("T001");

            Assert.IsTrue(deleted);
            Assert.IsFalse(manager.IdExists("T001"));
            Assert.IsTrue(manager.IdExists("T002"));
        }

        [TestMethod]
        public void DeleteTask_UnknownId_ReturnsFalse()
        {
            TaskManager manager = MakeManager();

            Assert.IsFalse(manager.DeleteTask("T999"));
            Assert.AreEqual(2, manager.Count);
        }
    }
}
