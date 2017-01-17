using System;
using System.IO;
using System.Xml.Serialization;

namespace JustDoIt
{
	public static class Settings
	{
		private static readonly string appDir;
		private static readonly string settingsPath;

		static Settings()
		{
			appDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\JustDoIt";
			settingsPath = appDir + "\\settings.xml";
		}
		public static void Save(UserPreferences up)
		{
			if (!Directory.Exists(appDir))
			{
				Directory.CreateDirectory(appDir);
			}
			XmlSerializer serializer = new XmlSerializer(typeof(UserPreferences));
			using (FileStream file = new FileStream(settingsPath, FileMode.Create))
			using (StreamWriter writer = new StreamWriter(file))
			{
				serializer.Serialize(writer, up);
			}
		}
		public static UserPreferences Load()
		{
			if (File.Exists(settingsPath))
			{
				using (FileStream file = new FileStream(settingsPath, FileMode.Open))
				{
					XmlSerializer serializer = new XmlSerializer(typeof(UserPreferences));
					return (UserPreferences)serializer.Deserialize(file);
				}
			}

			return null;
		}
	}
}
