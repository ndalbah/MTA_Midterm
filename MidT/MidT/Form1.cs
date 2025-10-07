using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidT
{
    public partial class Form1 : Form
    {
        private bool OKToChange = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Dock = DockStyle.Fill;
        }

        internal static void msgAgeTooLow()
        {
            MessageBox.Show("Change rejected. Employee's age cannot be less than 18 years old.");
        }

        internal static void msgAgeTooHigh()
        {
            MessageBox.Show("Change rejected. Employee's age cannot be more than 120 years old.");
        }

        internal static void msgSalaryTooLow()
        {
            MessageBox.Show("Change rejected. Employee's salary cannot be less than CAD$15,000.");
        }

        private void toolStripMenuItemEmployees_Click(object sender, EventArgs e)
        {
            if (OKToChange)
            {
                dataGridView1.ReadOnly = false;
                dataGridView1.AllowUserToAddRows = true;
                dataGridView1.AllowUserToDeleteRows = true;
                dataGridView1.RowHeadersVisible = true;
                dataGridView1.Dock = DockStyle.Fill;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                employeesBindingSource.DataSource = Data.Employees.GetEmployees();
                employeesBindingSource.Sort = "EmpId";
                dataGridView1.DataSource = employeesBindingSource;

                dataGridView1.Columns["EmpId"].HeaderText = "Employee ID";
                dataGridView1.Columns["Name"].HeaderText = "Name";
                dataGridView1.Columns["DeptId"].HeaderText = "Department ID";


            }
        }

        private void toolStripMenuItemDepartments_Click(object sender, EventArgs e)
        {
            if (OKToChange)
            {
                dataGridView1.ReadOnly = false;
                dataGridView1.AllowUserToAddRows = true;
                dataGridView1.AllowUserToDeleteRows = true;
                dataGridView1.RowHeadersVisible = true;
                dataGridView1.Dock = DockStyle.Fill;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                departmentsBindingSource.DataSource = Data.Departments.GetDepartments();
                departmentsBindingSource.Sort = "DeptId";
                dataGridView1.DataSource = departmentsBindingSource;

                dataGridView1.Columns["DeptId"].HeaderText = "Department ID";
                dataGridView1.Columns["Name"].HeaderText = "Department Name";
                dataGridView1.Columns["MgrId"].HeaderText = "Manager ID";

            }
        }

        private void employeesBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            BuisnessLayer.Employees.UpdateEmployees();
        }

        private void departmentsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            BuisnessLayer.Departments.UpdateDepartments();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void menuStrip1_Click(object sender, EventArgs e)
        {
            OKToChange = true;

            BindingSource temp = (BindingSource)dataGridView1.DataSource;
            Validate();

            if (temp == employeesBindingSource)
            {
                if (BuisnessLayer.Employees.UpdateEmployees() == -1)
                {
                    OKToChange = false;
                }
            }
            else if (temp == departmentsBindingSource)
            {
                if (BuisnessLayer.Departments.UpdateDepartments() == -1)
                {
                    OKToChange = false;
                }
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Impossible to insert/update/delete");
            e.Cancel = false;
            OKToChange = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            BindingSource temp = (BindingSource)dataGridView1.DataSource;
 

            if (temp == employeesBindingSource)
            {
                if (BuisnessLayer.Employees.UpdateEmployees() == -1)
                {
                    OKToChange = false;
                }
            }
            else if (temp == departmentsBindingSource)
            {
                if (BuisnessLayer.Departments.UpdateDepartments() == -1)
                {
                    OKToChange = false;
                }
            }

            if (!OKToChange)
            {
                e.Cancel = true;
                OKToChange = true;
            }
        }
    }
}
