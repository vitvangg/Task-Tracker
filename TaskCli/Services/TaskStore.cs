using System.Text.Json;
using TaskCli.Models;

namespace TaskCli.Services;

public class TaskStore
{
    private readonly string _filePath =
        Path.Combine(Directory.GetCurrentDirectory(), "tasks.json");

    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private List<TaskItem> _tasks = new();

    public TaskStore()
    {
        Load();
    }

    private void Load()
    {
        if (!File.Exists(_filePath))
        {
            _tasks = new List<TaskItem>();
            Save(); // tạo file mới với nội dung []
            return;
        }

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            _tasks = new List<TaskItem>();
            return;
        }

        _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, _options)
                 ?? new List<TaskItem>();
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(_tasks, _options);
        File.WriteAllText(_filePath, json);
    }

    public TaskItem Add(string description)
    {
        var now = DateTime.Now;
        var task = new TaskItem
        {
            Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1,
            Description = description,
            Status = "todo",
            CreatedAt = now,
            UpdatedAt = now
        };

        _tasks.Add(task);
        Save();
        return task;
    }

    public bool Remove(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;

        _tasks.Remove(task);
        Save();
        return true;
    }

    public IEnumerable<TaskItem> List(string? status = null)
    {
        if (status == null) return _tasks;
        return _tasks.Where(t => t.Status == status);
    }
}