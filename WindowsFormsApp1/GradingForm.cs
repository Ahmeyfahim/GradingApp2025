using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class GradingForm : Form
    {
        public GradingForm()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            int score;
            if (int.TryParse(txtScore.Text, out score))
            {
                if (score > 100 || score < 0)
                    lblGrade.Text = "Not Applicable";
                else if (score >= 80)
                    lblGrade.Text = "A";
                else if (score >= 60)
                    lblGrade.Text = "B";
                else if (score >= 50)
                    lblGrade.Text = "C";
                else
                    lblGrade.Text = "D";
            }
            else
            {
                lblGrade.Text = "Enter a valid number!";
            }

            txtScore.Clear();
            txtScore.Focus();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }
    }
}
