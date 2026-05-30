using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeApplication.EmployeeNamespace;


namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                PartTimeEmployee emp = new PartTimeEmployee(
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtDepartment.Text,
                    txtJobtitle.Text
                );

                int hours = int.Parse(txtHours.Text);
                double rate = double.Parse(txtRate.Text);

                emp.computeSalary(hours, rate);

                FirstName.Text = "First name: " + emp.FirstName;
                LastName.Text = "Last name: " + emp.LastName;
                Salary.Text = "Basic salary: " + emp.BasicSalary.ToString("F2");
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }
    }
}
