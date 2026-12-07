namespace TaskTracker
{
    // A normal task. It has nothing extra, it just inherits everything from WorkItem.
    public class TaskItem : WorkItem
    {
        // Needed so JSON loading can create an empty TaskItem and fill it in.
        public TaskItem()
        {
        }

        public TaskItem(string id, string title, string assignee, DateTime dueDate, Priority priority)
            : base(id, title, assignee, dueDate, priority)
        {
        }

        // Our own version of the abstract method from WorkItem.
        public override string GetSummary()
        {
            return "[Task] " + Id + " - " + Title
                + " | Due: " + DueDate.ToString("yyyy-MM-dd")
                + " | Priority: " + Priority
                + " | Status: " + Status
                + " | Assignee: " + Assignee;
        }
    }
}
