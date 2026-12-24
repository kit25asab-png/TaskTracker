# Class Diagram

Shows the classes, the inheritance (`WorkItem` → `TaskItem` / `BugTask`) and the one interface (`IReportable`).
GitHub draws this diagram automatically. In Visual Studio Code you can view it with a Mermaid preview extension.

```mermaid
classDiagram
    direction TB

    class IReportable {
        <<interface>>
        +GetReportLine() string
    }

    class WorkItem {
        <<abstract>>
        -string _id
        -string _title
        -string _assignee
        +string Id
        +string Title
        +string Assignee
        +DateTime DueDate
        +Priority Priority
        +Status Status
        +GetSummary()* string
        +GetReportLine() string
    }

    class TaskItem {
        +GetSummary() string
    }

    class BugTask {
        -int _severity
        +int Severity
        +GetSummary() string
    }

    class Priority {
        <<enumeration>>
        Low
        Medium
        High
    }

    class Status {
        <<enumeration>>
        ToDo
        InProgress
        Done
    }

    class TaskFactory {
        <<static>>
        +CreateTask(type, id, title, assignee, dueDate, priority, severity)$ WorkItem
    }

    class TaskManager {
        -List~WorkItem~ _tasks
        +int Count
        +GetAll() List~WorkItem~
        +IdExists(id) bool
        +FindById(id) WorkItem
        +AddTask(task) void
        +ChangeStatus(id, newStatus) bool
        +DeleteTask(id) bool
    }

    class FileStorage {
        -string _filePath
        +Save(tasks) bool
        +Load() List~WorkItem~
    }

    class Logger {
        <<singleton>>
        -Logger _instance$
        -string _filePath
        -Logger()
        +Instance$ Logger
        +Info(message) void
        +Error(message) void
    }

    class SearchSort {
        <<static>>
        +LinearSearch(tasks, text)$ List~WorkItem~
        +SortById(tasks)$ List~WorkItem~
        +BinarySearchById(sortedTasks, id)$ int
        +BubbleSortByDueDate(tasks)$ List~WorkItem~
        +BubbleSortByPriority(tasks)$ List~WorkItem~
        +BuiltInSortByDueDate(tasks)$ List~WorkItem~
        +BuiltInSortByPriority(tasks)$ List~WorkItem~
        +SameOrder(first, second)$ bool
    }

    class ReportWriter {
        -string _filePath
        +WriteReport(tasks) bool
        -AddSection(lines, heading, items) void
    }

    class App {
        -FileStorage _storage
        -TaskManager _manager
        +Run() void
    }

    class Program {
        Main: new App().Run()
    }

    IReportable <|.. WorkItem : implements
    WorkItem <|-- TaskItem : inherits
    WorkItem <|-- BugTask : inherits
    WorkItem --> Priority
    WorkItem --> Status

    TaskFactory ..> TaskItem : creates
    TaskFactory ..> BugTask : creates
    TaskManager o-- WorkItem : holds many
    ReportWriter ..> IReportable : uses

    Program --> App : creates
    App --> TaskManager
    App --> FileStorage
    App ..> TaskFactory
    App ..> SearchSort
    App ..> ReportWriter
    TaskManager ..> Logger
    FileStorage ..> Logger
    ReportWriter ..> Logger
```

## How to read it
- `<|..` dashed line with a hollow triangle = **implements an interface** (WorkItem implements IReportable).
- `<|--` solid line with a hollow triangle = **inheritance** (TaskItem and BugTask are WorkItems).
- `o--` hollow diamond = **aggregation** (TaskManager holds a list of WorkItems).
- `..>` dashed arrow = **uses / depends on**.
- `*` after a method = **abstract** (no code in WorkItem, each child writes its own).
- `$` = **static** (belongs to the class, not to an object).
- `-` = private, `+` = public.
