using System;

namespace TaskMaster
{
    public struct TaskPriority
    {
        public int PriorityLevel;
    }

    public class UserTask
    {
        public string TaskName;
        public string Description;
    }

    class Program
    {
        static void Main()
        {
            TaskPriority taskPriority = new TaskPriority();
            taskPriority.PriorityLevel = 3;

            UserTask userTask = new UserTask();
            userTask.TaskName = "Complete C# assignment";
            userTask.Description = "Finish all tasks";

            Console.WriteLine($"Task: {userTask.TaskName},\nTask Description: {userTask.Description},\nPriority: {taskPriority.PriorityLevel}");
        }
    }
}