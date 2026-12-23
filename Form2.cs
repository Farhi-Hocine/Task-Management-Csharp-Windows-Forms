using System;
using System.Drawing;
using System.Windows.Forms;

namespace _05_CheckedListBox_Project
{
    public partial class Form2 : Form
    {
        // Class-level controls
        Label label1, label2, label3;
        CheckedListBox clbTasks;
        TextBox txtTask;
        Button btnAddTask , button1;
        CheckedListBox clbTasksToDo, clbTasksDone;
        Button btnMarkDone, btnResetToDo, btnResetDone;

        public Form2()
        {
            InitializeComponent();
            BuildUI(); // Build UI dynamically
        }

        private void BuildUI()
        {
            // ================= FORM =================
            this.Text = "Task Assignment System";
            this.Size = new Size(1000, 600);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ================= TITLE =================
            label1 = new Label();
            label1.Text = "Task Assignment System";
            label1.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(33, 37, 41);
            label1.AutoSize = true;
            label1.Location = new Point(30, 20);

            // ================= CHECKEDLISTBOX =================
            clbTasks = new CheckedListBox();
            clbTasks.Location = new Point(30, 80);
            clbTasks.Size = new Size(400, 250);
            clbTasks.CheckOnClick = true;
            clbTasks.BorderStyle = BorderStyle.FixedSingle;

            // ================= TEXTBOX =================
            txtTask = new TextBox();
            txtTask.Location = new Point(30, 350);
            txtTask.Size = new Size(280, 30);
            txtTask.BorderStyle = BorderStyle.FixedSingle;
            txtTask.Text = "Enter new task...";
            txtTask.ForeColor = Color.Gray;

            // ================= ADD BUTTON =================
            btnAddTask = new Button();
            btnAddTask.Text = "Add Task";
            btnAddTask.Location = new Point(320, 350);
            btnAddTask.Size = new Size(110, 30);
            btnAddTask.BackColor = Color.FromArgb(0, 123, 255);
            btnAddTask.ForeColor = Color.White;
            btnAddTask.FlatStyle = FlatStyle.Flat;
            btnAddTask.FlatAppearance.BorderSize = 0;
            btnAddTask.Cursor = Cursors.Hand;
            btnAddTask.Click += BtnAddTask_Click;

            // ================= ASSIGN BUTTON =================
            button1 = new Button();
            button1.Text = "Assign Tasks";
            button1.Location = new Point(30, 400);
            button1.Size = new Size(200, 40);
            button1.BackColor = Color.FromArgb(40, 167, 69);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            button1.Click += Button1_Click;
            // ================= RIGHT SIDE =================
            // Label To Do
            label2 = new Label();
            label2.Text = "Tasks To Do";
            label2.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            label2.Location = new Point(500, 80);
            label2.AutoSize = true;

            // CheckedListBox To Do
            clbTasksToDo = new CheckedListBox();
            clbTasksToDo.Location = new Point(500, 120);
            clbTasksToDo.Size = new Size(400, 150);
            clbTasksToDo.BorderStyle = BorderStyle.FixedSingle;
            clbTasksToDo.CheckOnClick = true;
            clbTasksToDo.Font = new Font("Segoe UI", 10);

            // ================= BUTTONS UNDER ToDo =================
            btnMarkDone = new Button();
            btnMarkDone.Text = "Mark as Done";
            btnMarkDone.Size = new Size(130, 35);
            btnMarkDone.Location = new Point(500, 280);
            btnMarkDone.BackColor = Color.FromArgb(40, 167, 69);
            btnMarkDone.ForeColor = Color.White;
            btnMarkDone.FlatStyle = FlatStyle.Flat;
            btnMarkDone.FlatAppearance.BorderSize = 0;
            btnMarkDone.Cursor = Cursors.Hand;
            btnMarkDone.Click += BtnMarkDone_Click;

            btnResetToDo = new Button();
            btnResetToDo.Text = "Reset To do";
            btnResetToDo.Size = new Size(130, 35);
            btnResetToDo.Location = new Point(640, 280);
            btnResetToDo.BackColor = Color.FromArgb(255, 193, 7);
            btnResetToDo.ForeColor = Color.Black;
            btnResetToDo.FlatStyle = FlatStyle.Flat;
            btnResetToDo.FlatAppearance.BorderSize = 0;
            btnResetToDo.Cursor = Cursors.Hand;
            btnResetToDo.Click += BtnResetToDo_Click;

            btnResetDone = new Button();
            btnResetDone.Text = "Reset Done";
            btnResetDone.Size = new Size(130, 35);
            btnResetDone.Location = new Point(500, 520);
            btnResetDone.BackColor = Color.FromArgb(220, 53, 69);
            btnResetDone.ForeColor = Color.White;
            btnResetDone.FlatStyle = FlatStyle.Flat;
            btnResetDone.FlatAppearance.BorderSize = 0;
            btnResetDone.Cursor = Cursors.Hand;
            btnResetDone.Click += BtnResetDone_Click;
            // ================= Tasks Done Section =================
            label3 = new Label();
            label3.Text = "Tasks Done";
            label3.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            label3.Location = new Point(500, 330);
            label3.AutoSize = true;

            clbTasksDone = new CheckedListBox();
            clbTasksDone.Location = new Point(500, 370);
            clbTasksDone.Size = new Size(400, 150);
            clbTasksDone.BorderStyle = BorderStyle.FixedSingle;
            clbTasksDone.DrawMode = DrawMode.OwnerDrawFixed;
            clbTasksDone.ItemHeight = 20;
            clbTasksDone.Enabled = false; // readonly
            // ================= ADD CONTROLS =================
            this.Controls.Add(label1);
            this.Controls.Add(clbTasks);
            this.Controls.Add(txtTask);
            this.Controls.Add(btnAddTask);
            this.Controls.Add(button1);
            this.Controls.Add(label2);
            this.Controls.Add(clbTasksToDo);
            this.Controls.Add(btnMarkDone);
            this.Controls.Add(btnResetToDo);
            this.Controls.Add(btnResetDone);
            this.Controls.Add(label3);
            this.Controls.Add(clbTasksDone);
        }

        private void ResetToDo()
        {
            for (int i = clbTasksToDo.Items.Count - 1; i >= 0; i--)
            {
                clbTasks.Items.Add(clbTasksToDo.Items[i]);
                clbTasksToDo.Items.RemoveAt(i);
            }
        }
        private void BtnResetToDo_Click(object sender, EventArgs e)
        {
            ResetToDo();
        }

        private void BtnResetDone_Click(object sender, EventArgs e)
        {
            clbTasksDone.Items.Clear();
        }

        private void BtnMarkDone_Click(object sender, EventArgs e)
        {
            AssignTasks(clbTasksToDo, clbTasksDone);
            RemoveCheckedTasks(clbTasksToDo);
            for (int i = 0; i < clbTasksDone.Items.Count; i++)
            {
                clbTasksDone.SetItemChecked(i, true);
            }
        }

        private void AssignTasks(CheckedListBox clbSource,CheckedListBox clbDestination)
        {
            for (int i = 0; i < clbSource.CheckedItems.Count; i++)
            {
                clbDestination.Items.Add(clbSource.CheckedItems[i].ToString());
            }
        }
        private void RemoveCheckedTasks(CheckedListBox clb)
        {

            for (int i = clb.CheckedIndices.Count - 1; i >= 0; i--)
            {
                clb.Items.RemoveAt(clb.CheckedIndices[i]);
            }
        }
        private void Button1_Click(object sender, EventArgs e)
        {
            AssignTasks(clbTasks,clbTasksToDo);
            RemoveCheckedTasks(clbTasks);
        }

        private bool AddTask()
        {
            string task = txtTask.Text;
            if (!string.IsNullOrWhiteSpace(task) && !string.IsNullOrEmpty(task))
            {
                clbTasks.Items.Add(task);
                return true;
            }
            return false;
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            if (!AddTask())
                MessageBox.Show("Write a Task", "No Task", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}