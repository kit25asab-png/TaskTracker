namespace TaskTracker
{
    // Enums limit the choices to a fixed list, so a typo like "Hihg" can never be saved.
    public enum Priority
    {
        Low = 1,
        Medium = 2,
        High = 3
    }

    public enum Status
    {
        ToDo,
        InProgress,
        Done
    }
}
