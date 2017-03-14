namespace JustDoIt.WF
{
	partial class MainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.taskTree = new System.Windows.Forms.TreeView();
			this.taskImages = new System.Windows.Forms.ImageList(this.components);
			this.taskText = new System.Windows.Forms.TextBox();
			this.splitter1 = new System.Windows.Forms.Splitter();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(801, 24);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// fileToolStripMenuItem
			// 
			this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.exitToolStripMenuItem});
			this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
			this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
			this.fileToolStripMenuItem.Text = "&File";
			// 
			// newToolStripMenuItem
			// 
			this.newToolStripMenuItem.Name = "newToolStripMenuItem";
			this.newToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
			this.newToolStripMenuItem.Text = "&New";
			this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
			// 
			// openToolStripMenuItem
			// 
			this.openToolStripMenuItem.Name = "openToolStripMenuItem";
			this.openToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
			this.openToolStripMenuItem.Text = "&Open...";
			this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
			// 
			// saveToolStripMenuItem
			// 
			this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
			this.saveToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
			this.saveToolStripMenuItem.Text = "&Save...";
			this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
			// 
			// exitToolStripMenuItem
			// 
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			this.exitToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
			this.exitToolStripMenuItem.Text = "&Exit";
			this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
			// 
			// taskTree
			// 
			this.taskTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.taskTree.Dock = System.Windows.Forms.DockStyle.Fill;
			this.taskTree.ImageIndex = 0;
			this.taskTree.ImageList = this.taskImages;
			this.taskTree.LabelEdit = true;
			this.taskTree.Location = new System.Drawing.Point(0, 24);
			this.taskTree.Name = "taskTree";
			this.taskTree.SelectedImageIndex = 0;
			this.taskTree.Size = new System.Drawing.Size(801, 502);
			this.taskTree.TabIndex = 1;
			this.taskTree.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.taskTree_AfterLabelEdit);
			this.taskTree.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.taskTree_AfterCollapse);
			this.taskTree.AfterExpand += new System.Windows.Forms.TreeViewEventHandler(this.taskTree_AfterExpand);
			this.taskTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.taskTree_AfterSelect);
			this.taskTree.KeyDown += new System.Windows.Forms.KeyEventHandler(this.taskTree_KeyDown);
			// 
			// taskImages
			// 
			this.taskImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("taskImages.ImageStream")));
			this.taskImages.TransparentColor = System.Drawing.Color.Transparent;
			this.taskImages.Images.SetKeyName(0, "undone.png");
			this.taskImages.Images.SetKeyName(1, "inprocess.png");
			this.taskImages.Images.SetKeyName(2, "done.png");
			// 
			// taskText
			// 
			this.taskText.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.taskText.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.taskText.Location = new System.Drawing.Point(0, 386);
			this.taskText.Multiline = true;
			this.taskText.Name = "taskText";
			this.taskText.Size = new System.Drawing.Size(801, 140);
			this.taskText.TabIndex = 2;
			this.taskText.Leave += new System.EventHandler(this.taskText_Leave);
			// 
			// splitter1
			// 
			this.splitter1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.splitter1.Location = new System.Drawing.Point(0, 382);
			this.splitter1.Name = "splitter1";
			this.splitter1.Size = new System.Drawing.Size(801, 4);
			this.splitter1.TabIndex = 3;
			this.splitter1.TabStop = false;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(801, 526);
			this.Controls.Add(this.splitter1);
			this.Controls.Add(this.taskText);
			this.Controls.Add(this.taskTree);
			this.Controls.Add(this.menuStrip1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MainMenuStrip = this.menuStrip1;
			this.MinimumSize = new System.Drawing.Size(200, 200);
			this.Name = "MainForm";
			this.Text = "JustDoIt";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
			this.Load += new System.EventHandler(this.MainForm_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
		private System.Windows.Forms.TreeView taskTree;
		private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
		private System.Windows.Forms.TextBox taskText;
		private System.Windows.Forms.Splitter splitter1;
		private System.Windows.Forms.ImageList taskImages;
	}
}

