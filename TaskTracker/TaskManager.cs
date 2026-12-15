namespace TaskTracker
{
    // Keeps all the tasks in one list and does the basic jobs:
    // add, view, change status and delete.
    public class TaskManager
    {
        // List<WorkItem> is a generic collection: it can hold TaskItems AND BugTasks,
        // because both of them are WorkItems.
        // It is private so other classes cannot add or remove tasks without our checks.
        private List<WorkItem> _tasks;

        public TaskManager()
        {
            _tasks = new List<WorkItem>();
        }

        // Used when the app starts with tasks loaded from the JSON file.
        public TaskManager(List<WorkItem> tasks)
        {
            _tasks = tasks;
        }

        public int Count
        {
            get { return _tasks.Count; }
        }

        // Gives back a COPY of the list, so sorting or changing the copy
        // does not mess up our real list.
        public List<WorkItem> GetAll()
        {
            return new List<WorkItem>(_tasks);
        }

        public bool IdExists(string id)
        {
            return FindById(id) != null;
        }

        // Simple loop to find one task. Returns null if there is no task with that ID.
        public WorkItem? FindById(string id)
        {
            // IDs are stored in upper case (see WorkItem), so compare in upper case too.
            string searchId = id.Trim().ToUpper();

            foreach (WorkItem task in _tasks)
            {
                if (task.Id == searchId)
                {
                    return task;
                }
            }
            return null;
        }

        public void AddTask(WorkItem task)
        {
            // Two tasks with the same ID would make search, status change and delete confusing,
            // so we refuse it. The menu catches this and asks for a different ID.
            if (IdExists(task.Id))
            {
                throw new ArgumentException("A task with ID " + task.Id + " already exists.");
            }

            _tasks.Add(task);
            Logger.Instance.Info("Task " + task.Id + " created");
        }

        // Returns false if the ID was not found, so the menu can show a message.
        public bool ChangeStatus(string id, Status newStatus)
        {
            WorkItem? task = FindById(id);
            if (task == null)
            {
                return false;
            }

            Status oldStatus = task.Status;
            task.Status = newStatus;
            Logger.Instance.Info("Task " + task.Id + " status changed from " + oldStatus + " to " + newStatus);
            return true;
        }

        // Returns false if the ID was not found.
        public bool DeleteTask(string id)
        {
            WorkItem? task = FindById(id);
            if (task == null)
            {
                return false;
            }

            _tasks.Remove(task);
            Logger.Instance.Info("Task " + task.Id + " deleted");
            return true;
        }
    }
}
