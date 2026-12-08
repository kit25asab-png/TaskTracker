namespace TaskTracker
{
    // PATTERN: Factory - one place decides WHICH kind of task to create.
    // The menu just says "make me a bug" or "make me a task" and does not need to
    // know about TaskItem or BugTask. If we add a new task type later, only this
    // class has to change.
    public static class TaskFactory
    {
        // type should be "task" or "bug". Severity is only used for bugs.
        public static WorkItem CreateTask(string type, string id, string title, string assignee,
                                          DateTime dueDate, Priority priority, int severity)
        {
            string cleanType = type.Trim().ToLower();

            if (cleanType == "task")
            {
                return new TaskItem(id, title, assignee, dueDate, priority);
            }
            else if (cleanType == "bug")
            {
                return new BugTask(id, title, assignee, dueDate, priority, severity);
            }
            else
            {
                // Unknown type: throw so the caller can catch it and ask again.
                throw new ArgumentException("Unknown task type: " + type + ". Use 'task' or 'bug'.");
            }
        }
    }
}
