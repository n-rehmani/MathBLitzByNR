using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace makonggame
{
    public partial class DivisionEasy : Form
    {
        FormResizer resizer;
        Random random = new Random();
        int num1;

        int max;
        int min;

        int num2;
        int result; private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        void Easydivide()
        {

            num1 = random.Next(1,50);
            num2 = random.Next(1, 50);
            while(num1 % num2 != 0)
            {

                num1 = random.Next(1, 50);

            }
            result= num1/num2;
           

                lblQuestion1.Text = $"{num1} / {num2} = ?";
        }
        public DivisionEasy()
        {
            InitializeComponent();
            Easydivide();CenterPanel();
            CenterPanel();
            lblQuestion1.ForeColor = Color.Yellow;
            lblQuestion1.BackColor = Color.ForestGreen;
            resizer = new FormResizer(this);

        }

        private void easydivide_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            int userAnswer;

            if (int.TryParse(txtAnswer.Text, out userAnswer))
            {
                if (userAnswer == result)
                {

                    lblScore.Text = "Score: ";

                    lblResult.Text = "Correct!";

                    Easydivide();

                    txtAnswer.Clear();
                }
                else
                {
                    lblResult.Text = "Wrong! Try again.";
                }
            }
            else
            {
                lblResult.Text = "Please enter a valid number.";
            }
        }

        private void NextQuestion_Click(object sender, EventArgs e)
        {
            Easydivide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }
    }
}
