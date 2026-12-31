# Class Diagram

Shows the classes, the inheritance (`WorkItem` → `TaskItem` / `BugTask`) and the one interface (`IReportable`).
GitHub draws this diagram automatically. In Visual Studio Code you can view it with a Mermaid preview extension.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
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
        -KeepBrokenCopy() void
    }

    class Logger {
        <<singleton>>
        -Logger _instance$
        -string _filePath
        -Logger()
        +Logger Instance$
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
    TaskManager "1" o-- "0..*" WorkItem : holds many
    ReportWriter ..> IReportable : uses

    Program --> App : creates
    App "1" *-- "1" TaskManager
    App "1" *-- "1" FileStorage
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
- `*--` filled diamond = **composition** (App creates and owns its TaskManager and FileStorage).
- `o--` hollow diamond = **aggregation** (TaskManager holds a list of WorkItems).
- `..>` dashed arrow = **uses / depends on**.
- `*` after a method = **abstract** (no code in WorkItem, each child writes its own).
- `$` = **static** (belongs to the class, not to an object).
- `-` = private, `+` = public.
