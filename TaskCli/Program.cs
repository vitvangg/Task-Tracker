using TaskCli.Services;

var store = new TaskStore();

if (args.Length == 0)
{
    Console.WriteLine("Usage: task-cli <add|delete|list> ...");
    return;
}

switch (args[0])
{
    case "add":
        if (args.Length < 2) { Console.WriteLine("Missing description."); break; }
        var task = store.Add(args[1]);
        Console.WriteLine($"Task added successfully (ID: {task.Id})");
        break;

    case "delete":
        if (args.Length < 2 || !int.TryParse(args[1], out int id))
        {
            Console.WriteLine("Invalid ID.");
            break;
        }
        Console.WriteLine(store.Remove(id) ? "Task deleted." : "Task not found.");
        break;

    case "list":
        foreach (var t in store.List(args.ElementAtOrDefault(1)))
            Console.WriteLine($"[{t.Id}] {t.Description} ({t.Status})");
        break;

    default:
        Console.WriteLine("Unknown command.");
        break;
}