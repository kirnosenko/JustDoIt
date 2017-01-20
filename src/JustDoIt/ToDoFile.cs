using System;
using System.IO;
using System.Xml;

namespace JustDoIt
{
	public static class ToDoFile
	{
		public static void Save(ToDoTask task, string fileName)
		{
			XmlWriterSettings settings = new XmlWriterSettings();
			settings.Indent = true;
			settings.IndentChars = ("\t");

			using (FileStream file = new FileStream(fileName, FileMode.Create))
			using (XmlWriter writer = XmlWriter.Create(file, settings))
			{
				task.Serialize(writer);
			}
		}
		public static ToDoTask Load(string fileName)
		{
			ToDoTask rootTask = new ToDoTask("");

			using (FileStream file = new FileStream(fileName, FileMode.Open))
			using (XmlReader reader = XmlReader.Create(file))
			{
				rootTask.Deserialize(reader);
			}
			return rootTask;
		}
	}
}
