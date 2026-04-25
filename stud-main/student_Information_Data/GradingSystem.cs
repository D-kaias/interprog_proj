using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_Information_Data
{
    public partial class GradingSystem : Form
    {
        public GradingSystem()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double sub1 = Convert.ToDouble(txtSub1.Text);
                double sub2 = Convert.ToDouble(txtSub2.Text);
                double sub3 = Convert.ToDouble(txtSub3.Text);

                double average = (sub1 + sub2 + sub3) / 3;

                txtAve.Text = average.ToString("0.00");

                if (average >= 75)
                {
                    txtRemarks.Text = "Passed";
                }
                else
                {
                    txtRemarks.Text = "Failed";
                }
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric grades.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            // Hide current Login form
            this.Hide();
        }
    }
}
