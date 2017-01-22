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
			Backup(fileName);

			ToDoTask rootTask = new ToDoTask("");

			using (FileStream file = new FileStream(fileName, FileMode.Open))
			using (XmlReader reader = XmlReader.Create(file))
			{
				rootTask.Deserialize(reader);
			}

			return rootTask;
		}
		public static void Backup(string fileName)
		{
			string backupFileName = fileName + string.Format("_{0:0000}{1:00}{2:00}",  DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

			if (!File.Exists(backupFileName))
			{
				File.Copy(fileName, backupFileName);
			}
		}
	}
}
