using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();  // Connects to your Designer (UI)
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Enter password to proceed", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (password == "123")
            {
                GradingForm gradeForm = new GradingForm();
                gradeForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Closes the whole app
        }
    }
}
