using System;
using System.Collections.Generic;
using System.Xml;

namespace JustDoIt
{
    public class ToDoTask
    {
		private bool done;
		private LinkedList<ToDoTask> innerTasks;

		public ToDoTask(string name)
		{
			this.Name = name;
			this.Text = "";
			this.Expanded = false;
			this.done = false;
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
		public void Serialize(XmlWriter writer)
		{
			writer.WriteStartElement("task");
			writer.WriteAttributeString("name", Name);
			writer.WriteAttributeString("text", Text);
			writer.WriteAttributeString("expanded", Expanded ? "1" : "0");
			writer.WriteAttributeString("tasks", innerTasks.Count.ToString());
			if (innerTasks.Count == 0)
			{
				writer.WriteAttributeString("done", done ? "1" : "0");
			}

			foreach (var t in innerTasks)
			{
				t.Serialize(writer);
			}
			
			writer.WriteEndElement();
		}
		public void Deserialize(XmlReader reader)
		{
			reader.ReadToFollowing("task");
			Name = reader.GetAttribute("name");
			Text = reader.GetAttribute("text");
			Expanded = reader.GetAttribute("expanded") == "1";
			int tasks = Convert.ToInt32(reader.GetAttribute("tasks"));
			if (tasks == 0)
			{
				done = reader.GetAttribute("done") == "1";
			}

			for (int i = 0; i < tasks; i++)
			{
				ToDoTask innerTask = new ToDoTask("");
				innerTask.Deserialize(reader);
				innerTasks.AddLast(innerTask);
			}
		}

		public string Name
		{
			get; set;
		}
		public string Text
		{
			get; set;
		}
		public bool Expanded
		{
			get; set;
		}
		public bool Done
		{
			get
			{
				if (!HasSubTasks)
				{
					return done;
				}
				else
				{
					foreach (var t in innerTasks)
					{
						if (!t.Done)
						{
							return false;
						}
					}
					return true;
				}
			}
			set
			{
				if (!HasSubTasks)
				{
					done = value;
				}
			}
		}
		public bool HasSubTasks
		{
			get
			{
				return innerTasks.Count > 0;
			}
		}
		public int TotalTaskCount
		{
			get
			{
				if (innerTasks.Count == 0)
				{
					return 1;
				}
				else
				{
					int counter = 0;
					foreach (var t in innerTasks)
					{
						counter += t.TotalTaskCount;
					}
					return counter;
				}
			}
		}
		public int DoneTaskCount
		{
			get
			{
				if (innerTasks.Count == 0)
				{
					return done ? 1 : 0;
				}
				else
				{
					int counter = 0;
					foreach (var t in innerTasks)
					{
						counter += t.DoneTaskCount;
					}
					return counter;
				}
			}
		}
    }
}
