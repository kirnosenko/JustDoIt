using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace JustDoIt.WF
{
	public partial class MainForm : Form
	{
		private const string AppName = "JustDoIt";

		private string currentFilePath;
		private ToDoTask rootTask;

		public MainForm()
		{
			currentFilePath = null;
			rootTask = null;

			InitializeComponent();
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			UserPreferences up = Settings.Load();
			if (up != null)
			{
				Location = new System.Drawing.Point(up.PositionX, up.PositionY);
				Size = new System.Drawing.Size(up.SizeX, up.SizeY);
				taskText.Size = new System.Drawing.Size(0, up.TextSizeY);
				if (File.Exists(up.ToDoListToOpenPath))
				{
					LoadFile(up.ToDoListToOpenPath);
				}
			}
			if (rootTask == null)
			{
				CreateNewToDoList();
			}
		}
		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			UserPreferences up = new UserPreferences()
			{
				PositionX = Location.X,
				PositionY = Location.Y,
				SizeX = Size.Width,
				SizeY = Size.Height,
				TextSizeY = taskText.Size.Height,
				ToDoListToOpenPath = currentFilePath
			};
			Settings.Save(up);

			if (currentFilePath != null)
			{
				SaveFile(currentFilePath);
			}
		}
		private void newToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CreateNewToDoList();
		}
		private void openToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenFileDialog openDialog = new OpenFileDialog();

			openDialog.InitialDirectory = "c:\\";
			if (currentFilePath != null)
			{
				openDialog.InitialDirectory = Path.GetDirectoryName(currentFilePath);
			}
			openDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
			openDialog.FilterIndex = 1;

			if (openDialog.ShowDialog() == DialogResult.OK)
			{
				LoadFile(openDialog.FileName);
			}
		}
		private void saveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveDialog = new SaveFileDialog();

			saveDialog.InitialDirectory = "c:\\";
			if (currentFilePath != null)
			{
				saveDialog.InitialDirectory = Path.GetDirectoryName(currentFilePath);
			}
			saveDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
			saveDialog.FilterIndex = 1;
			saveDialog.FileName = "ToDo.xml";

			if (saveDialog.ShowDialog() == DialogResult.OK)
			{
				SaveFile(saveDialog.FileName);
			}
		}
		private void exitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Close();
		}
		private void taskTree_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.KeyCode)
			{
				// Add new subtask
				case Keys.Insert:
					AddTaskToSelected("new task");
					e.Handled = true;
					e.SuppressKeyPress = true;
					break;
				// Delete selected task
				case Keys.Delete:
					DeleteSelectedTask();
					e.Handled = true;
					e.SuppressKeyPress = true;
					break;
				// Mark task as done
				case Keys.Enter:
					InvertSelectedTask();
					e.Handled = true;
					e.SuppressKeyPress = true;
					break;
				// Rename selected task
				case Keys.F2:
					taskTree.SelectedNode.BeginEdit();
					e.Handled = true;
					e.SuppressKeyPress = true;
					break;
				default:
					break;
			}
		}
		private void taskTree_AfterCollapse(object sender, TreeViewEventArgs e)
		{
			((ToDoTask)e.Node.Tag).Expanded = e.Node.IsExpanded;
		}
		private void taskTree_AfterExpand(object sender, TreeViewEventArgs e)
		{
			((ToDoTask)e.Node.Tag).Expanded = e.Node.IsExpanded;
		}
		private void taskTree_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
		{
			string name = e.Label ?? e.Node.Text;

			if (name != null && name != "")
			{
				((ToDoTask)e.Node.Tag).Name = name;
			}
			else
			{
				e.CancelEdit = true;
			}
		}
		private void taskTree_AfterSelect(object sender, TreeViewEventArgs e)
		{
			taskText.Text = (e.Node.Tag as ToDoTask).Text;
		}
		private void taskText_Leave(object sender, EventArgs e)
		{
			(taskTree.SelectedNode.Tag as ToDoTask).Text = taskText.Text;
		}

		private void SaveFile(string fileName)
		{
			ToDoFile.Save(rootTask, fileName);

			currentFilePath = fileName;
			Text = AppName + " --- " + currentFilePath;
		}
		private void LoadFile(string fileName)
		{
			rootTask = ToDoFile.Load(fileName);
			CreateTaskTree();

			currentFilePath = fileName;
			Text = AppName + " --- " + currentFilePath;
		}

		private void CreateNewToDoList()
		{
			rootTask = new ToDoTask("all tasks");
			rootTask.AddSubTask(new ToDoTask("task 1"));
			rootTask.AddSubTask(new ToDoTask("task 2"));
			CreateTaskTree();

			currentFilePath = null;
			Text = AppName;
		}
		private void CreateTaskTree()
		{
			ToDoTask[] tasksOnDepth = new ToDoTask[100];
			TreeNode[] nodesOnDepth = new TreeNode[100];

			taskTree.Nodes.Clear();
			rootTask.CreateMap((task,depth) =>
			{
				tasksOnDepth[depth] = task;

				TreeNode newNode = null;
				if (depth == 0)
				{
					newNode = taskTree.Nodes.Add(task.Name);
				}
				else
				{
					newNode = nodesOnDepth[depth-1].Nodes.Add(task.Name);
				}
				newNode.Tag = task;
				UpdateNodeIcon(newNode);
				nodesOnDepth[depth] = newNode;
			}, 0);

			foreach (TreeNode node in taskTree.Nodes)
			{
				ExpandNode(node);
			}
		}
		private void ExpandNode(TreeNode node)
		{
			if ((node.Tag as ToDoTask).Expanded)
			{
				node.Expand();
			}
			foreach (TreeNode n in node.Nodes)
			{
				ExpandNode(n);
			}
		}
		private bool YesNoDialog(string text)
		{
			return MessageBox.Show(
				text,
				Text,
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question,
				MessageBoxDefaultButton.Button2
			) == System.Windows.Forms.DialogResult.Yes;
		}
		private void AddTaskToSelected(string taskName)
		{
			TreeNode nodeToAddIn = taskTree.SelectedNode;
			ToDoTask parentTask = (ToDoTask)nodeToAddIn.Tag;
			ToDoTask newTask = new ToDoTask(taskName);
			TreeNode newNode = nodeToAddIn.Nodes.Insert(0, taskName);
			newNode.Tag = newTask;

			parentTask.AddSubTask(newTask);

			taskTree.SelectedNode = newNode;
			newNode.BeginEdit();
		}
		private void DeleteSelectedTask()
		{
			TreeNode nodeToRemove = taskTree.SelectedNode;
			ToDoTask taskToRemove = (ToDoTask)nodeToRemove.Tag;

			if (taskToRemove == rootTask)
			{
				return;
			}

			ToDoTask parentTask = (ToDoTask)nodeToRemove.Parent.Tag;
			string message = string.Format("Remove task \"{0}\"{1}?", taskToRemove.Name, taskToRemove.HasSubTasks ? " and all its subtasks" : "");
			if (YesNoDialog(message))
			{
				parentTask.RemoveSubTask(taskToRemove);
				nodeToRemove.Remove();
			}
		}
		private void InvertSelectedTask()
		{
			TreeNode node = taskTree.SelectedNode;
			ToDoTask task = (ToDoTask)node.Tag;
			
			task.Done = !task.Done;

			UpdateNodeIcon(node);
		}
		private void UpdateNodeIcon(TreeNode node)
		{
			ToDoTask task = (ToDoTask)node.Tag;

			int taskTotal = task.TotalTaskCount;
			int taskDone = task.DoneTaskCount;

			if (taskDone == taskTotal)
			{
				node.ImageIndex = 2;
			}
			else if (taskDone > 0)
			{
				node.ImageIndex = 1;
			}
			else
			{
				node.ImageIndex = 0;
			}
			node.SelectedImageIndex = node.ImageIndex;

			if (node.Parent != null)
			{
				UpdateNodeIcon(node.Parent);
			}
		}
	}
}
