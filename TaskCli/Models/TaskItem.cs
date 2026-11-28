namespace TaskCli.Models;

public class TaskItem {
    public int Id { set; get;}
    public string Description { set; get;} = "";
    public string Status { set; get;} = "todo";
    public DateTime CreatedAt { set; get;}
    public DateTime UpdatedAt { set; get;}
}