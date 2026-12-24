# Sequence Diagram – Add task

What happens, step by step, when the user chooses **1 Add task** from the menu.

```mermaid
sequenceDiagram
    actor User
    participant App
    participant TaskManager
    participant TaskFactory
    participant WorkItem as TaskItem / BugTask
    participant Logger
    participant LogFile as log.txt

    User->>App: chooses "1"
    App->>User: Type (task/bug)?
    User->>App: "bug"

    loop until the ID is not already used
        App->>User: ID?
        User->>App: "B005"
        App->>TaskManager: IdExists("B005")
        TaskManager-->>App: false
    end

    App->>User: Title, Assignee, Due date, Priority, Severity?
    User->>App: answers (each one re-asked if invalid)

    App->>TaskFactory: CreateTask("bug", "B005", ...)
    TaskFactory->>WorkItem: new BugTask(...)
    WorkItem-->>TaskFactory: BugTask object
    TaskFactory-->>App: WorkItem

    App->>TaskManager: AddTask(task)
    TaskManager->>TaskManager: IdExists check again
    alt ID is new
        TaskManager->>TaskManager: _tasks.Add(task)
        TaskManager->>Logger: Info("Task B005 created")
        Logger->>LogFile: append "date | INFO | Task B005 created"
        App->>User: "Task B005 added."
    else ID already exists
        TaskManager-->>App: throws ArgumentException
        App->>Logger: Error("Add task failed: ...")
        App->>User: "Task not added: ..."
    end
```

## Notes
- The ID is checked twice: once while typing (so the user does not fill in every field first)
  and again inside `TaskManager.AddTask` (so no other code can ever add a duplicate).
- `App` never writes `new BugTask(...)` itself. The factory decides which class to create.
- The task is only saved to `tasks.json` when the user chooses **8 Save** or **0 Exit**.
