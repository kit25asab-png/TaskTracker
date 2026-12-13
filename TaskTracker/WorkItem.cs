using System.Text.Json.Serialization;

namespace TaskTracker
{
    // Abstract base class: it holds what EVERY kind of task has in common.
    // It is abstract because a plain "work item" is never created on its own,
    // only a TaskItem or a BugTask.
    // ": IReportable" means WorkItem promises to have a GetReportLine() method.
    //
    // The three JSON lines below are needed because WorkItem is abstract.
    // When saving, JSON adds "Type": "task" or "Type": "bug" to each object.
    // When loading, it reads that word to know which class to create.
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
    [JsonDerivedType(typeof(TaskItem), "task")]
    [JsonDerivedType(typeof(BugTask), "bug")]
    public abstract class WorkItem : IReportable
    {
        // Private fields so other classes cannot put bad values in directly.
        // They must go through the properties below, which check the value first (encapsulation).
        private string _id = "";
        private string _title = "";
        private string _assignee = "";

        public string Id
        {
            get { return _id; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ID cannot be empty.");
                }
                // Upper case so "t001" and "T001" count as the same ID.
                _id = value.Trim().ToUpper();
            }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Title cannot be empty.");
                }
                _title = value.Trim();
            }
        }

        public string Assignee
        {
            get { return _assignee; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Assignee cannot be empty.");
                }
                _assignee = value.Trim();
            }
        }

        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; }

        // Every new task starts as ToDo.
        public Status Status { get; set; } = Status.ToDo;

        // Empty constructor is needed later so JSON loading can create the object.
        protected WorkItem()
        {
        }

        protected WorkItem(string id, string title, string assignee, DateTime dueDate, Priority priority)
        {
            Id = id;
            Title = title;
            Assignee = assignee;
            DueDate = dueDate;
            Priority = priority;
        }

        // Abstract method: no code here, each child class MUST write its own version.
        // This is polymorphism - the same call gives a different result for each type.
        public abstract string GetSummary();

        // This keeps the promise made by IReportable.
        // Written once here, so TaskItem and BugTask both get it for free.
        public string GetReportLine()
        {
            return Id + " | " + Title
                + " | Due " + DueDate.ToString("yyyy-MM-dd")
                + " | " + Priority
                + " | " + Status
                + " | " + Assignee;
        }
    }
}
