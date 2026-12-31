# Task & Project Tracker

[![.NET Build and Test](https://github.com/kit25asab-png/TaskTracker/actions/workflows/dotnet-desktop.yml/badge.svg)](https://github.com/kit25asab-png/TaskTracker/actions/workflows/dotnet-desktop.yml)

This is a menu-driven C# console app for a small team that wants one list of its tasks and bugs.
It shows who is doing what, puts the most urgent work first, and writes a short report of
anything late or due this week. I built it with .NET 8 for the university module CET2007.

**Contents:** [Quick start](#quick-start) · [The menu](#the-menu) · [Example](#example) ·
[Class diagrams](#class-diagrams) · [Sequence diagrams](#sequence-diagrams) ·
[Design decisions](#design-decisions) · [Searching and sorting](#searching-and-sorting) ·
[Files and errors](#files-and-errors) · [Tests](#tests) · [Known limits](#known-limits) ·
[Code map](#code-map)

## Quick start

You need the .NET 8 SDK. `dotnet --list-sdks` should show a line starting with `8.0`.

```
git clone https://github.com/kit25asab-png/TaskTracker.git
cd TaskTracker/TaskTracker
dotnet run
```

The second `TaskTracker` folder matters. The app looks for `tasks.json` in the folder it is
started from, and the 12 sample tasks are in that one.

In Visual Studio, open `TaskTracker.sln`, make **TaskTracker** the startup project and press **F5**.
The sample file is copied next to the program during the build, so the same tasks appear.

## The menu

| Key | Action | Good to know |
|:---:|---|---|
| 1 | Add task | Choose a normal task or a bug. A bug also asks for a severity from 1 to 5. |
| 2 | View all | Prints one line for each task. Bugs show their severity. |
| 3 | Change status | ToDo, InProgress or Done. |
| 4 | Delete task | Removes the task with the ID you type. |
| 5 | Search | Part of a title or name, or one exact ID. |
| 6 | Sort | By due date or by priority. This changes what is shown, not the saved order. |
| 7 | Export report | Creates `report.txt`, which lists what is late and what is due within a week. |
| 8 | Save | Writes the list to `tasks.json`. |
| 0 | Exit | Saves first, then closes. |

## Example

Here a bug is added with three mistakes on the way: an ID that is taken, a date in the wrong
format, and a word where a number should be. Only the wrong answer is asked for again.

```
Type (task/bug): bug
ID (e.g. T001): B001
ID B001 is already used, please choose another one.
ID (e.g. T001): B010
Title: Menu text is cut off
Assignee: Sabin
Due date (yyyy-MM-dd): 12/01/2027
Please use the format yyyy-MM-dd, for example 2026-12-20.
Due date (yyyy-MM-dd): 2027-01-05
Priority (1 = Low, 2 = Medium, 3 = High): high
That is not a number, please try again.
Priority (1 = Low, 2 = Medium, 3 = High): 3
Severity (1 to 5): 4
Task B010 added.
```

## Class diagrams

The classes are split into three diagrams so that the text stays readable.

### Part 1: the tasks

`WorkItem` holds everything a task and a bug have in common. The two child classes only add
what is different about them.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
classDiagram
    direction LR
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
        #WorkItem()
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
        +CreateTask(type, id, ...)$ WorkItem
    }
    IReportable <|.. WorkItem : implements
    WorkItem <|-- TaskItem
    WorkItem <|-- BugTask
    WorkItem --> Priority
    WorkItem --> Status
    TaskItem <.. TaskFactory : creates
    BugTask <.. TaskFactory : creates
```

### Part 2: menu, task list, storage and log

`App` owns the task list and the file storage. It also writes to `Logger`, but that arrow is left
out to keep the picture clear.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
classDiagram
    direction LR
    class Program
    class App {
        -FileStorage _storage
        -TaskManager _manager
        +Run() void
        -AddTask() void
        -ViewAll() void
        -ChangeStatus() void
        -DeleteTask() void
        -Search() void
        -Sort() void
        -ExportReport() void
        -SaveTasks() void
        -ReadNumber(prompt, min, max) int
        -ReadDate(prompt) DateTime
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
        -JsonSerializerOptions _options
        +Save(tasks) bool
        +Load() List~WorkItem~
        -KeepBrokenCopy() void
    }
    class Logger {
        <<singleton>>
        -Logger _instance$
        -string _filePath
        +Logger Instance$
        -Logger()
        +Info(message) void
        +Error(message) void
    }
    class WorkItem {
        <<abstract>>
    }
    Program ..> App : creates
    App "1" *-- "1" TaskManager
    App "1" *-- "1" FileStorage
    TaskManager "1" o-- "0..*" WorkItem
    TaskManager ..> Logger : logs
    FileStorage ..> Logger : logs
    FileStorage ..> WorkItem : saves and loads
```

### Part 3: searching, sorting and the report

`ReportWriter` reads its lines through `IReportable`, so it does not depend on tasks or bugs.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
classDiagram
    direction LR
    class App {
        +Run() void
    }
    class SearchSort {
        <<static>>
        +LinearSearch(tasks, text)$ List~WorkItem~
        +SortById(tasks)$ List~WorkItem~
        +BinarySearchById(sortedTasks, id)$ int
        +CompareByDueDate(a, b)$ int
        +CompareByPriority(a, b)$ int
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
    class IReportable {
        <<interface>>
        +GetReportLine() string
    }
    class WorkItem {
        <<abstract>>
        +GetReportLine() string
    }
    class Logger {
        <<singleton>>
        +Info(message) void
        +Error(message) void
    }
    App ..> SearchSort : searches and sorts
    App ..> ReportWriter : exports
    SearchSort ..> WorkItem : compares
    ReportWriter ..> IReportable : reads lines
    ReportWriter ..> Logger : logs
    IReportable <|.. WorkItem : implements
```

## Sequence diagrams

The first diagram shows the whole app. After that there is one for loading and one for each menu option.

### The whole app

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant FileStorage
    participant TaskManager
    participant Helpers as TaskFactory / SearchSort / ReportWriter
    participant Logger

    Note over User,Logger: 1. Start
    App->>FileStorage: Load()
    FileStorage-->>App: list of tasks
    App->>TaskManager: new TaskManager(tasks)

    Note over User,Logger: 2. Main loop
    loop until the user chooses 0
        App->>User: show menu
        User->>App: option 1 to 8
        opt option needs a factory, search, sort or report
            App->>Helpers: do the work
            Helpers-->>App: result
        end
        App->>TaskManager: read or change tasks
        TaskManager->>Logger: Info(...) for each change
        App->>User: show the result
    end

    Note over User,Logger: 3. Exit
    App->>TaskManager: GetAll()
    TaskManager-->>App: copy of the list
    App->>FileStorage: Save(tasks)
    App->>User: "Goodbye!"
```

### Start: loading the tasks

An earlier version opened with no tasks when the file was damaged and then, on exit, saved that empty
list over it, so tasks that could have been repaired were lost. The app now copies the file first.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    participant Program
    participant App
    participant FileStorage
    participant File as tasks.json
    participant Logger

    Program->>App: new App()
    App->>FileStorage: Load()
    alt file is missing
        FileStorage->>Logger: Info("No tasks.json found...")
        FileStorage-->>App: empty list
    else file is correct
        FileStorage->>File: ReadAllText
        File-->>FileStorage: JSON text
        FileStorage->>Logger: Info("Loaded 12 tasks...")
        FileStorage-->>App: list of TaskItem and BugTask
    else file is broken or has an invalid value
        FileStorage->>File: ReadAllText
        File-->>FileStorage: JSON text
        FileStorage->>Logger: Error("Broken JSON...")
        FileStorage->>File: copy to tasks.json.broken
        FileStorage-->>App: empty list
    end
    Program->>App: Run()
```

### Option 1: add task

The ID is checked twice. The first check saves the user from filling in the whole form for nothing.
The second one is inside `TaskManager`, so no other code can add a duplicate.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskFactory
    participant TaskManager
    participant Logger

    User->>App: 1, then type "bug"
    loop until the ID is not already used
        User->>App: ID "B005"
        App->>TaskManager: IdExists("B005")
        TaskManager-->>App: false
    end
    User->>App: title, assignee, date, priority, severity
    Note over User,App: a wrong answer is asked again
    App->>TaskFactory: CreateTask("bug", "B005", ...)
    TaskFactory-->>App: new BugTask as a WorkItem
    App->>TaskManager: AddTask(task)
    alt ID is new
        TaskManager->>Logger: Info("Task B005 created")
        App->>User: "Task B005 added."
    else ID already exists
        TaskManager-->>App: throws ArgumentException
        App->>User: "Task not added: ..."
        App->>Logger: Error("Add task failed: ...")
    end
```

### Option 2: view all

Each item is asked for its own summary, so a bug can show its severity and a task does not.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant WorkItem as TaskItem / BugTask

    User->>App: 2
    App->>TaskManager: Count
    alt there are no tasks
        App->>User: "No tasks yet."
    else there are tasks
        App->>TaskManager: GetAll()
        TaskManager-->>App: copy of the list
        loop each task
            App->>WorkItem: GetSummary()
            WorkItem-->>App: "[Task] ..." or "[Bug] ..."
            App->>User: print the line
        end
    end
```

### Option 3: change status

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant WorkItem as TaskItem / BugTask
    participant Logger

    User->>App: 3, ID "T002", new status 3
    App->>TaskManager: ChangeStatus("T002", Done)
    TaskManager->>TaskManager: FindById("T002")
    alt task is found
        TaskManager->>WorkItem: Status = Done
        TaskManager->>Logger: Info("... from InProgress to Done")
        TaskManager-->>App: true
        App->>User: "Status updated."
    else no task has this ID
        TaskManager-->>App: false
        App->>User: "No task found with ID T002"
    end
```

### Option 4: delete task

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant Logger

    User->>App: 4, ID "T003"
    App->>TaskManager: DeleteTask("T003")
    TaskManager->>TaskManager: FindById("T003")
    alt task is found
        TaskManager->>TaskManager: _tasks.Remove(task)
        TaskManager->>Logger: Info("Task T003 deleted")
        TaskManager-->>App: true
        App->>User: "Task deleted."
    else no task has this ID
        TaskManager-->>App: false
        App->>User: "No task found with ID T003"
    end
```

### Option 5: search

Binary search only works on a sorted list, so the copy is sorted by ID before it is searched.

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant SearchSort
    participant Logger

    User->>App: 5, then 1 (text) or 2 (exact ID)
    alt 1: title or assignee
        User->>App: "login"
        App->>TaskManager: GetAll()
        TaskManager-->>App: copy of the list
        App->>SearchSort: LinearSearch(tasks, "login")
        SearchSort-->>App: every matching task
    else 2: exact ID
        User->>App: "T005"
        App->>TaskManager: GetAll()
        TaskManager-->>App: copy of the list
        App->>SearchSort: SortById(tasks)
        SearchSort-->>App: sorted list
        App->>SearchSort: BinarySearchById(sorted, "T005")
        SearchSort-->>App: position, or -1
    end
    App->>Logger: Info(what was found)
    App->>User: matching tasks, or a "not found" message
```

### Option 6: sort

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant SearchSort
    participant Logger

    User->>App: 6, then 1 (due date)
    App->>TaskManager: GetAll()
    TaskManager-->>App: copy of the list
    App->>SearchSort: BubbleSortByDueDate(tasks)
    SearchSort-->>App: sorted list
    App->>TaskManager: GetAll()
    TaskManager-->>App: another copy
    App->>SearchSort: BuiltInSortByDueDate(tasks)
    SearchSort-->>App: list sorted by List.Sort
    App->>User: print the bubble sort result
    App->>SearchSort: SameOrder(sorted, builtInSorted)
    SearchSort-->>App: true
    App->>User: "... give the same order: Yes"
    App->>Logger: Info("Tasks sorted by due date...")
```

### Option 7: export report

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant ReportWriter
    participant Item as IReportable
    participant File as report.txt
    participant Logger

    User->>App: 7
    App->>TaskManager: GetAll()
    TaskManager-->>App: copy of the list
    App->>ReportWriter: WriteReport(tasks)
    ReportWriter->>ReportWriter: skip Done, split into overdue and next 7 days
    loop each task in the two lists
        ReportWriter->>Item: GetReportLine()
        Item-->>ReportWriter: one line of text
    end
    alt file can be written
        ReportWriter->>File: WriteAllLines
        ReportWriter->>Logger: Info("Report exported...")
        ReportWriter-->>App: true
        App->>User: "Report saved to report.txt"
    else file is locked or not allowed
        ReportWriter->>User: "Could not write the report"
        ReportWriter->>Logger: Error("Report export failed")
        ReportWriter-->>App: false
    end
```

### Options 8 and 0: save and exit

```mermaid
%%{init: {"theme": "base", "fontFamily": "Times New Roman, serif", "themeVariables": {"fontFamily": "Times New Roman, serif", "background": "#ffffff", "primaryColor": "#ffffff", "primaryTextColor": "#000000", "primaryBorderColor": "#000000", "secondaryColor": "#ffffff", "tertiaryColor": "#ffffff", "mainBkg": "#ffffff", "nodeBorder": "#000000", "lineColor": "#000000", "textColor": "#000000", "classText": "#000000", "edgeLabelBackground": "#ffffff", "actorBkg": "#ffffff", "actorBorder": "#000000", "actorTextColor": "#000000", "actorLineColor": "#bbbbbb", "signalColor": "#000000", "signalTextColor": "#000000", "labelBoxBkgColor": "#ffffff", "labelBoxBorderColor": "#000000", "labelTextColor": "#000000", "loopTextColor": "#000000", "noteBkgColor": "#ffffff", "noteBorderColor": "#000000", "noteTextColor": "#000000"}}}%%
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant FileStorage
    participant File as tasks.json
    participant Logger

    User->>App: 8 (save) or 0 (exit)
    App->>TaskManager: GetAll()
    TaskManager-->>App: copy of the list
    App->>FileStorage: Save(tasks)
    alt file can be written
        FileStorage->>File: WriteAllText(json)
        FileStorage->>Logger: Info("Saved 12 tasks...")
        FileStorage-->>App: true
        App->>User: "Saved 12 tasks."
    else file is locked or not allowed
        FileStorage->>User: "Could not save tasks"
        FileStorage->>Logger: Error("Save failed")
        FileStorage-->>App: false
    end
    opt user chose 0
        App->>User: "Goodbye!"
    end
```

## Design decisions

| Decision | Reason | The cost |
|---|---|---|
| `WorkItem` is an abstract class | Shared fields and checks are written once. `View all` calls `GetSummary()` on each item, and each type gives its own line. | Every new type must inherit from it. |
| Properties check their values | An empty title or a severity of 9 is refused, whether it was typed in or loaded from the file. | One bad value stops the whole file from loading. |
| `GetAll()` returns a copy | Sorting for the screen can never change the real list. | A little extra memory each time. |
| `ReportWriter` works with `IReportable` | It needs one line of text from each item and nothing else, so it does not depend on tasks or bugs. | One more type to understand in a small app. |
| **Factory:** `TaskFactory` | The menu passes on "task" or "bug". Choosing the class happens in one place. | The severity is passed even for a normal task, which ignores it. |
| **Singleton:** `Logger` | All classes write to one `log.txt` in one format. | Shared objects are harder to replace in tests. |
| Loops instead of LINQ | Each step of the search and sort code can be read and followed in the debugger. | The code is longer. |

## Searching and sorting

| Method | Used for | Cost for *n* tasks |
|---|---|---|
| Linear search | Part of a title or assignee, in any order | O(n) |
| Binary search | One exact ID, on a list sorted by ID | O(log n) after sorting |
| Bubble sort, written by hand | Due date, priority and ID | O(n²) |
| `List.Sort` | Checking the bubble sort | O(n log n) |

With 12 tasks, binary search needs at most 4 comparisons. The list has to be sorted first, so
for a single search on a list this small it is not really faster. It is included to show how the method works.

Bubble sort stops early when a pass makes no swaps. It is slow for long lists, but easy to check by
hand, and a team list is short. After each sort the app runs `List.Sort` with the same rules and
prints whether both gave the same order. Tasks with the same priority are ordered by due date, and
tasks that are still equal are ordered by ID, so the result is always the same.

## Files and errors

All files are created in the folder the app is started from.

| File | What is in it |
|---|---|
| `tasks.json` | Every task. `"Type": "task"` or `"Type": "bug"` tells the app which class to create. |
| `tasks.json.broken` | The original text of a file the app could not read. |
| `report.txt` | The latest report. Each export replaces the last one. |
| `log.txt` | A line for each important action, such as `2026-12-31 16:17:04 \| INFO \| Task B010 created`. |

| If this happens | The app does this |
|---|---|
| No `tasks.json` | Opens with no tasks. The file appears after the first save. |
| Broken JSON, or a value that is not allowed | Keeps a copy, shows a message and starts empty. |
| A file is locked or access is denied | Shows the reason, writes it to the log and keeps running. |
| Text, a huge number or an empty line is typed | Explains the problem and asks again. |
| An unknown ID is used | Says that no task was found. Nothing is changed. |

## Tests

From the folder with `TaskTracker.sln`:

```
dotnet test
```

There are 45 MSTest tests. The ones that write files clean up after themselves.

| Area | Tests | Examples |
|---|:---:|---|
| Tasks, bugs and the factory | 13 | Empty titles, severity just outside 1 to 5, unknown types |
| Task list | 6 | Unknown IDs, and changing a copy leaves the real list alone |
| Searching and sorting | 7 | Every position in a binary search, and tasks with the same date |
| Files and report | 6 | A missing file, a damaged file and its copy, finished tasks left out |
| Menu | 7 | Typed input from start to exit, including wrong answers |
| Main features (`TaskTrackerTests`) | 6 | Duplicate IDs, and saving then loading |

GitHub Actions builds the project and runs these tests on every push and pull request.
The badge at the top shows the latest result.

## Known limits

- Changes are saved by option 8 or on exit. Closing the window skips both, so new work is lost.
- A task cannot be edited after it is added, apart from its status.
- Only the newest damaged file is kept, because each copy uses the same name.
- If `tasks.json` is locked by another program at the start, the app opens with an empty list and
  no copy is made. Close the window instead of choosing Exit, because Exit would save the empty list.
- The app is for one person at a time. Two copies using one file would overwrite each other.

## Code map

```
TaskTracker.sln
├── TaskTracker/
│   ├── Program.cs         starts the app, nothing else
│   ├── App.cs             menu, questions and answers
│   ├── WorkItem.cs        shared base class
│   ├── TaskItem.cs        a normal task
│   ├── BugTask.cs         a task with a severity
│   ├── Enums.cs           Priority and Status
│   ├── IReportable.cs     what the report needs from an item
│   ├── TaskFactory.cs     picks the class to create
│   ├── TaskManager.cs     the list and its rules
│   ├── SearchSort.cs      searching and sorting
│   ├── FileStorage.cs     tasks.json
│   ├── ReportWriter.cs    report.txt
│   ├── Logger.cs          log.txt
│   └── tasks.json         12 sample tasks
├── TaskTracker.Tests/     45 tests, one file for each main class
├── docs/                  the diagrams on their own, and the commit log
└── .github/workflows/     build and test on GitHub
```

More: [all classes in one diagram](docs/ClassDiagram.md) · [sequence diagrams](docs/SequenceDiagram.md) · [commit log](docs/git_commit_log.txt)
