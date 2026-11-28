# Task Tracker CLI

A simple command-line task manager built with C# / .NET. Tasks are stored in a `tasks.json` file in the current directory.

Project URL: https://roadmap.sh/projects/task-tracker

## Requirements

[.NET SDK](https://dotnet.microsoft.com/download) (latest LTS)

## Run

```bash
cd TaskCli
dotnet run -- add "Buy groceries"
```

The `--` separates `dotnet` arguments from the app's arguments.

Or build an executable:

```bash
dotnet publish -c Release -o out
./out/task-cli list        # Windows: .\out\task-cli.exe list
```

## Commands

```bash
task-cli add "Buy groceries"
task-cli update 1 "Buy groceries and cook dinner"
task-cli delete 1
task-cli mark-in-progress 1
task-cli mark-done 1
task-cli list
task-cli list todo
task-cli list in-progress
task-cli list done
```

Descriptions containing spaces must be wrapped in quotes.

## Data format

```json
[
  {
    "id": 1,
    "description": "Buy groceries",
    "status": "todo",
    "createdAt": "2026-11-28T10:00:00",
    "updatedAt": "2026-11-28T10:00:00"
  }
]
```

`status` is one of `todo`, `in-progress`, or `done`.
