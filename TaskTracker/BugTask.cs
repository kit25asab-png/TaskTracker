namespace TaskTracker
{
    // A bug is a task with one extra thing: how serious the bug is.
    public class BugTask : WorkItem
    {
        private int _severity = 1;

        // Severity from 1 (minor) to 5 (critical). The check stops impossible values like 0 or 99.
        public int Severity
        {
            get { return _severity; }
            set
            {
                if (value < 1 || value > 5)
                {
                    throw new ArgumentException("Severity must be between 1 and 5.");
                }
                _severity = value;
            }
        }

        // Needed so JSON loading can create an empty BugTask and fill it in.
        public BugTask()
        {
        }

        public BugTask(string id, string title, string assignee, DateTime dueDate, Priority priority, int severity)
            : base(id, title, assignee, dueDate, priority)
        {
            Severity = severity;
        }

        // Different from TaskItem's version: it also shows the severity.
        public override string GetSummary()
        {
            return "[Bug]  " + Id + " - " + Title
                + " | Severity: " + Severity + "/5"
                + " | Due: " + DueDate.ToString("yyyy-MM-dd")
                + " | Priority: " + Priority
                + " | Status: " + Status
                + " | Assignee: " + Assignee;
        }
    }
}
