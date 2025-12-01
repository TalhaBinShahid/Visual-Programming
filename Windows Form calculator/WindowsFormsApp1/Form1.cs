using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textNum1.Text);
            double n2 = Convert.ToDouble(textNum2.Text);
            Result.Text = (n1 + n2).ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textNum1.Text);
            double n2 = Convert.ToDouble(textNum2.Text);
            Result.Text = (n1 - n2).ToString();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textNum1.Text);
            double n2 = Convert.ToDouble(textNum2.Text);
            Result.Text = (n1 * n2).ToString();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(textNum1.Text);
            double n2 = Convert.ToDouble(textNum2.Text);

            if (n2 == 0)
            {
                Result.Text = "Cannot divide by zero!";
            }
            else
            {
                Result.Text = (n1 / n2).ToString();
            }
        }
    }
}
