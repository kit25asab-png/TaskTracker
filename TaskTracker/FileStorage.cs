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

        // Returns true if the save worked, false if it failed, so the menu can tell the user.
        public bool Save(List<WorkItem> tasks)
        {
            try
            {
                string json = JsonSerializer.Serialize(tasks, _options);
                File.WriteAllText(_filePath, json);
                Logger.Instance.Info("Saved " + tasks.Count + " tasks to " + _filePath);
                return true;
            }
            catch (IOException ex)
            {
                // For example: the file is open in another program.
                Console.WriteLine("Could not save tasks: " + ex.Message);
                Logger.Instance.Error("Save failed: " + ex.Message);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                // For example: no permission to write in this folder.
                Console.WriteLine("Could not save tasks (no permission): " + ex.Message);
                Logger.Instance.Error("Save failed, no permission: " + ex.Message);
                return false;
            }
        }

        // Always gives back a list, even when something is wrong with the file,
        // because the app must never crash because of a file.
        public List<WorkItem> Load()
        {
            // First run: there is no file yet. That is normal, so just start empty.
            if (!File.Exists(_filePath))
            {
                Logger.Instance.Info("No " + _filePath + " found, starting with an empty list");
                return new List<WorkItem>();
            }

            try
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
            catch (JsonException ex)
            {
                // The file is broken: empty, half written, or edited by hand with a mistake.
                Console.WriteLine("The tasks file is broken, starting with an empty list.");
                Logger.Instance.Error("Broken JSON in " + _filePath + ": " + ex.Message);
                KeepBrokenCopy();
                return new List<WorkItem>();
            }
            catch (ArgumentException ex)
            {
                // The JSON is readable but has a bad value, for example an empty title
                // or Severity 9. Our property checks in WorkItem/BugTask throw this.
                Console.WriteLine("The tasks file has an invalid value, starting with an empty list.");
                Logger.Instance.Error("Invalid value in " + _filePath + ": " + ex.Message);
                KeepBrokenCopy();
                return new List<WorkItem>();
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not read the tasks file, starting with an empty list.");
                Logger.Instance.Error("Could not read " + _filePath + ": " + ex.Message);
                return new List<WorkItem>();
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("No permission to read the tasks file, starting with an empty list.");
                Logger.Instance.Error("No permission to read " + _filePath + ": " + ex.Message);
                return new List<WorkItem>();
            }
        }

        // The app saves on exit, which would replace the broken file with an empty list.
        // So we copy the broken file first, and the user can still repair it by hand.
        private void KeepBrokenCopy()
        {
            string copyPath = _filePath + ".broken";

            try
            {
                File.Copy(_filePath, copyPath, true);
                Console.WriteLine("Your old file was kept as " + copyPath);
                Logger.Instance.Info("Broken file copied to " + copyPath);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not keep a copy of the broken file: " + ex.Message);
                Logger.Instance.Error("Could not copy broken file: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("No permission to keep a copy of the broken file: " + ex.Message);
                Logger.Instance.Error("Could not copy broken file, no permission: " + ex.Message);
            }
        }
    }
}
