using System;

namespace JustDoIt
{
	[Serializable]
	public class UserPreferences
	{
		internal int _PositionX;
		public int PositionX
		{
			get { return _PositionX; }
			set { _PositionX = value; }
		}
		internal int _PositionY;
		public int PositionY
		{
			get { return _PositionY; }
			set { _PositionY = value; }
		}
		internal int _SizeX;
		public int SizeX
		{
			get { return _SizeX; }
			set { _SizeX = value; }
		}
		internal int _SizeY;
		public int SizeY
		{
			get { return _SizeY; }
			set { _SizeY = value; }
		}
		internal int _TextSizeY;
		public int TextSizeY
		{
			get { return _TextSizeY; }
			set { _TextSizeY = value; }
		}
		internal string _ToDoListToOpenPath;
		public string ToDoListToOpenPath
		{
			get { return _ToDoListToOpenPath; }
			set { _ToDoListToOpenPath = value; }
		}
	}
}
