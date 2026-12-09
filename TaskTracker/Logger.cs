namespace TaskTracker
{
    // PATTERN: Singleton - there is only ONE Logger in the whole program.
    // Every class uses Logger.Instance, so all messages go to the same log.txt
    // in the same format, and we never have two loggers writing to the file at once.
    public sealed class Logger
    {
        // The one and only Logger object. It starts as null and is made the first time it is needed.
        private static Logger? _instance;

        private readonly string _filePath;

        // Private constructor: no other class can write "new Logger()".
        // The only way to get a Logger is through Logger.Instance.
        private Logger()
        {
            _filePath = "log.txt";
        }

        public static Logger Instance
        {
            get
            {
                // Create the Logger only once, then keep giving back the same one.
                if (_instance == null)
                {
                    _instance = new Logger();
                }
                return _instance;
            }
        }

        public void Info(string message)
        {
            WriteLine("INFO", message);
        }

        public void Error(string message)
        {
            WriteLine("ERROR", message);
        }

        // One line per action, for example:
        // 2026-12-06 14:30:00 | INFO | Task T001 created
        private void WriteLine(string level, string message)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + level + " | " + message;

            try
            {
                // AppendAllText adds to the end of the file and creates the file if it is missing.
                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
            catch (IOException ex)
            {
                // A logging problem should never crash the app, so we only show a warning.
                Console.WriteLine("Warning: could not write to log file. " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Warning: no permission to write log file. " + ex.Message);
            }
        }
    }
}
