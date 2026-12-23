using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _05_CheckedListBox_Project
{
    public partial class Form1 : Form
    {

        private void SetupUI()
        {
            // Form Styling
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title (label1)
            label1.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(33, 37, 41);

            // Section Labels
            label2.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            label3.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            label2.ForeColor = Color.FromArgb(52, 58, 64);
            label3.ForeColor = Color.FromArgb(52, 58, 64);

            // CheckedListBox
            clbTasks.Font = new Font("Segoe UI", 10);
            clbTasks.BorderStyle = BorderStyle.FixedSingle;

            // ListBoxes
            lbTasksToDo.Font = new Font("Segoe UI", 10);
            lbTasksDone.Font = new Font("Segoe UI", 10);

            lbTasksToDo.BorderStyle = BorderStyle.FixedSingle;
            lbTasksDone.BorderStyle = BorderStyle.FixedSingle;

            // TextBox
            txtTask.BorderStyle = BorderStyle.FixedSingle;
            txtTask.ForeColor = Color.Black;

            // Add Button (btnAddTask)
            btnAddTask.BackColor = Color.FromArgb(0, 123, 255);
            btnAddTask.ForeColor = Color.White;
            btnAddTask.FlatStyle = FlatStyle.Flat;
            btnAddTask.FlatAppearance.BorderSize = 0;
            btnAddTask.Cursor = Cursors.Hand;

            // Assign Button (button1)
            button1.BackColor = Color.FromArgb(40, 167, 69);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;

            // Button UX
            btnAddTask.Height = 35;
            button1.Height = 35;

            // Spacing Improvements (optional fine-tuning)
            txtTask.Width = clbTasks.Width - btnAddTask.Width - 10;

            lbTasksToDo.SelectionMode = SelectionMode.MultiExtended;
        }
        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void clbTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTask_TextChanged(object sender, EventArgs e)
        {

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
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (AddTask())
                MessageBox.Show("Task is Added");
            else
                MessageBox.Show("No Task Added");

        }

        private void AssignTasks()
        {
            lbTasksToDo.Items.Clear();
            for (int i = 0; i < clbTasks.CheckedItems.Count; i++)
            {
                lbTasksToDo.Items.Add(clbTasks.CheckedItems[i].ToString());
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            AssignTasks();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbTasksToDo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lbTasksDone_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
