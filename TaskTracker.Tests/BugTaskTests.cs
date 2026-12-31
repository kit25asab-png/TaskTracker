namespace TaskTracker.Tests
{
    [TestClass]
    public class BugTaskTests
    {
        private static BugTask MakeBug(int severity)
        {
            return new BugTask("B001", "Crash on save", "Priya", new DateTime(2026, 12, 22), Priority.High, severity);
        }

        [TestMethod]
        public void Severity_LowestAndHighest_AreAccepted()
        {
            Assert.AreEqual(1, MakeBug(1).Severity);
            Assert.AreEqual(5, MakeBug(5).Severity);
        }

        [TestMethod]
        public void Severity_JustOutsideRange_IsRejected()
        {
            // 0 and 6 are the first values on each side that are not allowed.
            Assert.ThrowsException<ArgumentException>(() => MakeBug(0));
            Assert.ThrowsException<ArgumentException>(() => MakeBug(6));
        }

        [TestMethod]
        public void GetSummary_ShowsBugAndSeverity()
        {
            string summary = MakeBug(4).GetSummary();

            Assert.AreEqual("[Bug]  B001 - Crash on save | Severity: 4/5 | Due: 2026-12-22 | Priority: High | Status: ToDo | Assignee: Priya", summary);
        }
    }
}
