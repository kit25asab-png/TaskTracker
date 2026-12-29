# Task & Project Tracker

A simple C# console app (.NET 8) for keeping track of project tasks and bugs.
Made for university module CET2007.

## Purpose
Small teams need a quick way to see what has to be done, who is doing it and what is late.
This app lets you add tasks and bugs, update their status, find and sort them, save them
to a file, and export a report of overdue and upcoming work.

## Features
- **Add tasks and bugs** with a unique ID, title, assignee, due date and priority (Low / Medium / High). Bugs also have a severity (1–5).
- **Change status**: ToDo → InProgress → Done.
- **Delete** a task by its ID.
- **Search**: linear search by title or assignee (part of a word works), and binary search by exact ID.
- **Sort** by due date or priority with a hand-written bubble sort, checked against the built-in `List.Sort`.
- **Save and load** all tasks as JSON (`tasks.json`). A missing or broken file never crashes the app.
- **Report**: `report.txt` lists overdue tasks and tasks due in the next 7 days.
- **Log**: every important action is written to `log.txt`, e.g. `2026-12-06 14:30:00 | INFO | Task T001 created`.
- **Input checks**: bad numbers, bad dates and duplicate IDs are caught and the user is asked again.

## Menu
```
1 Add task      2 View all      3 Change status
4 Delete task   5 Search        6 Sort
7 Export report 8 Save          0 Exit (saves automatically)
```

## How to run
You need the **.NET 8 SDK** (check with `dotnet --list-sdks`, you should see an `8.0.x` line).

From the command line:
```
cd TaskTracker
dotnet run
```
Running from inside the `TaskTracker` folder loads the 12 sample tasks in `TaskTracker/tasks.json`.

From Visual Studio: open `TaskTracker.sln`, set **TaskTracker** as the startup project and press **F5**.
(`tasks.json` is copied next to the .exe, so the sample tasks load there too.)

Files created while the app runs (next to `tasks.json`): `log.txt` and `report.txt`.

## How to run the tests
```
dotnet test
```
Run this from the main folder (where `TaskTracker.sln` is). There are 6 MSTest tests: add a task,
reject a duplicate ID, linear search finds a task, binary search returns "not found",
bubble sort orders by due date, and JSON save-then-load gives the same tasks.
In Visual Studio: **Test → Run All Tests**.

## Project structure
```
TaskTracker.sln
├── TaskTracker/            the console app
│   ├── Program.cs          only creates App and calls Run()
│   ├── App.cs              menu loop and user input (with input checks)
│   ├── IReportable.cs      interface: GetReportLine()
│   ├── WorkItem.cs         abstract base class for all tasks
│   ├── TaskItem.cs         normal task
│   ├── BugTask.cs          bug with Severity
│   ├── Enums.cs            Priority and Status
│   ├── TaskFactory.cs      creates a TaskItem or BugTask
│   ├── TaskManager.cs      List<WorkItem>: add, view, change status, delete
│   ├── FileStorage.cs      save/load JSON with error handling
│   ├── Logger.cs           singleton, writes log.txt
│   ├── SearchSort.cs       linear search, binary search, bubble sort
│   ├── ReportWriter.cs     writes report.txt using IReportable
│   └── tasks.json          12 sample tasks
├── TaskTracker.Tests/      MSTest unit tests
└── docs/                   UML diagrams (class and sequence) and git commit log
```

## Design choices
- **Inheritance and polymorphism**: `WorkItem` is an abstract class with the shared fields.
  `TaskItem` and `BugTask` inherit from it and each override `GetSummary()` differently,
  so "View all" can call the same method on every task and get the right output for each type.
- **Encapsulation**: fields are private and set through properties that check the value
  (no empty title, severity only 1–5, IDs stored in upper case). `TaskManager` keeps its
  list private, so tasks can only be added through `AddTask`, which checks for duplicate IDs.
- **Interface**: `IReportable` has one method, `GetReportLine()`. `WorkItem` implements it, and
  `ReportWriter` only works with `IReportable`, so it does not need to know about task types.
- **Generic collection**: all tasks are stored in a `List<WorkItem>`.
- **JSON**: `System.Text.Json` with a `"Type"` field (`"task"` or `"bug"`) so the right class is
  created when loading. Enums are saved as words to keep the file readable.
- **Error handling**: try/catch around user input and file access. The app shows a message,
  logs it, and carries on instead of crashing.
- **Simple code on purpose**: plain loops and if/else instead of LINQ, so each algorithm is easy to follow.

## Design patterns
- **Singleton – `Logger`**: there must be only one logger so every class writes to the same
  `log.txt` in the same format. The constructor is private and `Logger.Instance` always returns the same object.
- **Factory – `TaskFactory`**: the menu asks for a "task" or a "bug" and the factory decides which
  class to create. Only the factory needs to change if a new task type is added.

## Search and sort
| Algorithm | Where | Notes |
|---|---|---|
| Linear search | `SearchSort.LinearSearch` | Checks every task; works on unsorted data and partial text. |
| Binary search | `SearchSort.BinarySearchById` | List is sorted by ID first; halves the search area each step. |
| Bubble sort | `SearchSort.BubbleSortByDueDate` / `ByPriority` | Swaps neighbours until sorted; stops early if a pass makes no swaps. |
| Built-in sort | `SearchSort.BuiltInSortByDueDate` / `ByPriority` | `List.Sort` with the same compare method, used to check the bubble sort gives the same order. |

## Documentation
- [Class diagram](docs/ClassDiagram.md)
- [Sequence diagram – Add task](docs/SequenceDiagram.md)
- [Git commit log](docs/git_commit_log.txt)

