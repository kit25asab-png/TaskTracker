namespace TaskTracker
{
    // Writes report.txt with two lists: overdue tasks and tasks due in the next 7 days.
    public class ReportWriter
    {
        private readonly string _filePath;

        public ReportWriter(string filePath)
        {
            _filePath = filePath;
        }

        // Returns true if the report was written, false if the file could not be saved.
        public bool WriteReport(List<WorkItem> tasks)
        {
            DateTime today = DateTime.Today;
            DateTime weekFromToday = today.AddDays(7);

            // We put the tasks into lists of IReportable, not WorkItem.
            // The writing part below only needs GetReportLine(), so it does not care
            // whether each item is a TaskItem or a BugTask - that is the point of the interface.
            List<IReportable> overdue = new List<IReportable>();
            List<IReportable> upcoming = new List<IReportable>();

            foreach (WorkItem task in tasks)
            {
                // A finished task is not overdue or upcoming, so skip it.
                if (task.Status == Status.Done)
                {
                    continue;
                }

                if (task.DueDate < today)
                {
                    overdue.Add(task);
                }
                else if (task.DueDate <= weekFromToday)
                {
                    upcoming.Add(task);
                }
            }

            List<string> lines = new List<string>();
            lines.Add("TASK REPORT - created " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            lines.Add("==========================================");
            lines.Add("");
            AddSection(lines, "OVERDUE TASKS (due before " + today.ToString("yyyy-MM-dd") + ")", overdue);
            lines.Add("");
            AddSection(lines, "DUE IN THE NEXT 7 DAYS (" + today.ToString("yyyy-MM-dd")
                              + " to " + weekFromToday.ToString("yyyy-MM-dd") + ")", upcoming);

            try
            {
                File.WriteAllLines(_filePath, lines);
                Logger.Instance.Info("Report exported to " + _filePath + " (" + overdue.Count
                                     + " overdue, " + upcoming.Count + " upcoming)");
                return true;
            }
            catch (IOException ex)
            {
                // For example: report.txt is open in another program.
                Console.WriteLine("Could not write the report: " + ex.Message);
                Logger.Instance.Error("Report export failed: " + ex.Message);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("No permission to write the report: " + ex.Message);
                Logger.Instance.Error("Report export failed, no permission: " + ex.Message);
                return false;
            }
        }

        // Adds a heading and one line per item. Only uses the IReportable interface.
        private void AddSection(List<string> lines, string heading, List<IReportable> items)
        {
            lines.Add(heading + " - " + items.Count + " task(s)");
            lines.Add("------------------------------------------");

            if (items.Count == 0)
            {
                lines.Add("(none)");
            }

            foreach (IReportable item in items)
            {
                lines.Add(item.GetReportLine());
            }
        }
    }
}
