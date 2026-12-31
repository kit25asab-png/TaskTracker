namespace TaskTracker.Tests
{
    [TestClass]
    public class SearchSortTests
    {
        private static TaskItem MakeTask(string id, string title, string assignee, int day, Priority priority)
        {
            return new TaskItem(id, title, assignee, new DateTime(2026, 12, day), priority);
        }

        // Four tasks in a mixed order. T001 and T004 have the same date, to test tie-breakers.
        private static List<WorkItem> MakeList()
        {
            return new List<WorkItem>
            {
                MakeTask("T003", "Write login page", "Aarav", 25, Priority.Low),
                MakeTask("T004", "Design database", "Priya", 10, Priority.High),
                MakeTask("T001", "Test login page", "Sabin", 10, Priority.Medium),
                MakeTask("T002", "Write user guide", "Priya", 5, Priority.High)
            };
        }

        // Joins the IDs into one string, so the order is easy to check.
        private static string Ids(List<WorkItem> tasks)
        {
            string result = "";
            foreach (WorkItem task in tasks)
            {
                result += task.Id + " ";
            }
            return result.Trim();
        }

        [TestMethod]
        public void LinearSearch_ByAssignee_FindsAllMatches()
        {
            Assert.AreEqual("T004 T002", Ids(SearchSort.LinearSearch(MakeList(), "priya")));
        }

        [TestMethod]
        public void SortById_MixedList_IsSortedAndOriginalIsNotChanged()
        {
            List<WorkItem> original = MakeList();

            List<WorkItem> sorted = SearchSort.SortById(original);

            Assert.AreEqual("T001 T002 T003 T004", Ids(sorted));
            Assert.AreEqual("T003 T004 T001 T002", Ids(original));
        }

        [TestMethod]
        public void BinarySearchById_FindsEveryPosition()
        {
            List<WorkItem> sorted = SearchSort.SortById(MakeList());

            // First and last are where an off-by-one mistake would show up.
            Assert.AreEqual(0, SearchSort.BinarySearchById(sorted, "T001"));
            Assert.AreEqual(1, SearchSort.BinarySearchById(sorted, "T002"));
            Assert.AreEqual(2, SearchSort.BinarySearchById(sorted, "t003"));
            Assert.AreEqual(3, SearchSort.BinarySearchById(sorted, "T004"));
        }

        [TestMethod]
        public void BubbleSortByDueDate_SameDate_UsesId()
        {
            Assert.AreEqual("T002 T001 T004 T003", Ids(SearchSort.BubbleSortByDueDate(MakeList())));
        }

        [TestMethod]
        public void BubbleSortByPriority_HighFirst()
        {
            Assert.AreEqual("T002 T004 T001 T003", Ids(SearchSort.BubbleSortByPriority(MakeList())));
        }

        [TestMethod]
        public void BuiltInSortByPriority_HighFirst()
        {
            Assert.AreEqual("T002 T004 T001 T003", Ids(SearchSort.BuiltInSortByPriority(MakeList())));
        }

        [TestMethod]
        public void SameOrder_DifferentOrderOrLength_ReturnsFalse()
        {
            List<WorkItem> shorter = MakeList();
            shorter.RemoveAt(3);

            Assert.IsFalse(SearchSort.SameOrder(MakeList(), SearchSort.SortById(MakeList())));
            Assert.IsFalse(SearchSort.SameOrder(MakeList(), shorter));
        }
    }
}
