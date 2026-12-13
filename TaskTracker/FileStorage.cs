using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskTracker
{
    // Saves the task list to a JSON file and loads it back when the app starts.
    public class FileStorage
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public FileStorage(string filePath)
        {
            _filePath = filePath;

            _options = new JsonSerializerOptions();
            // Indented so a person can open tasks.json and read it easily.
            _options.WriteIndented = true;
            // Save enums as words ("High") instead of numbers (3), which is easier to read.
            _options.Converters.Add(new JsonStringEnumConverter());
        }

        public void Save(List<WorkItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, _options);
            File.WriteAllText(_filePath, json);
            Logger.Instance.Info("Saved " + tasks.Count + " tasks to " + _filePath);
        }

        public List<WorkItem> Load()
        {
            string json = File.ReadAllText(_filePath);

            // The "Type" field in each JSON object tells it whether to make a TaskItem or a BugTask.
            List<WorkItem>? tasks = JsonSerializer.Deserialize<List<WorkItem>>(json, _options);

            // A file that only contains "null" gives back null, so use an empty list instead.
            if (tasks == null)
            {
                tasks = new List<WorkItem>();
            }

            Logger.Instance.Info("Loaded " + tasks.Count + " tasks from " + _filePath);
            return tasks;
        }
    }
}
