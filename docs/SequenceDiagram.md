# Sequence Diagrams

What happens between the classes, first for the whole app and then for each menu option.
GitHub draws these diagrams automatically.

## 1. Overview of the whole app
One picture of a full run: load at the start, the menu loop, and save on exit.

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

## 2. Start: load the saved tasks
Runs before the menu is shown. The app never crashes because of the file, and a broken file is copied before it can be overwritten.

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

## 3. Option 1: Add task
The ID is checked while typing, so the user does not fill in every field first. `TaskManager.AddTask` checks it again, so no other code can add a duplicate.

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

## 4. Option 2: View all
The same `GetSummary()` call gives a different line for a task and a bug (polymorphism).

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

## 5. Option 3: Change status
`ChangeStatus` returns `false` for an unknown ID, so the menu can show a message.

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

## 6. Option 4: Delete task
Works like Change status, but removes the task from the list.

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

## 7. Option 5: Search
Linear search for text, binary search for an exact ID. Binary search needs a sorted list first.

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

## 8. Option 6: Sort
The bubble sort result is compared with the built-in `List.Sort`. Sorting by priority works the same way.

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

## 9. Option 7: Export report
`ReportWriter` only uses `IReportable`, so it does not know about tasks and bugs.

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

## 10. Options 8 and 0: Save and Exit
Exit always saves first. Changes are only written to `tasks.json` here.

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
