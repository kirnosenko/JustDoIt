using System;
using System.Collections.Generic;

namespace JustDoIt
{
    public class ToDoTask
    {
		private LinkedList<ToDoTask> innerTasks;

		public ToDoTask(string name)
		{
			this.Name = name;
			this.innerTasks = new LinkedList<ToDoTask>();
		}
		public void AddSubTask(ToDoTask task)
		{
			innerTasks.AddFirst(task);
		}
		public void RemoveSubTask(ToDoTask task)
		{
			innerTasks.Remove(task);
		}
		public void CreateMap(Action<ToDoTask,int> mapper, int depth)
		{
			mapper(this, depth);
			foreach (var t in innerTasks)
			{
				t.CreateMap(mapper, depth + 1);
			}
		}

		public string Name
		{
			get; set;
		}
    }
}
