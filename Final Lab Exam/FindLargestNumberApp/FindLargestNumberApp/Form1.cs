using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FindLargestNumberApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3;

            // 2. Validate inputs using TryParse (prevents crashing on text input)
            bool isNum1Valid = double.TryParse(txtNum1.Text, out num1);
            bool isNum2Valid = double.TryParse(txtNum2.Text, out num2);
            bool isNum3Valid = double.TryParse(txtNum3.Text, out num3);

            // 3. Check if all inputs are valid numbers
            if (isNum1Valid && isNum2Valid && isNum3Valid)
            {
                // 4. Logic to find the largest number
                double largest = num1;

                if (num2 > largest)
                {
                    largest = num2;
                }

                if (num3 > largest)
                {
                    largest = num3;
                }

                // Alternatively, you can use the Math helper:
                // double largest = Math.Max(num1, Math.Max(num2, num3));

                // 5. Display the result
                lblResult.Text = "The largest number is: " + largest.ToString();
            }
            else
            {
                // Show error if inputs are not valid numbers
                MessageBox.Show("Please enter valid numeric values in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
