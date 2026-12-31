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
    public partial class AdditionMedium : Form
    {
        FormResizer resizer;
        public AdditionMedium()
        {
            InitializeComponent();
            CenterPanel();
            lblQuestion1.ForeColor = Color.Yellow;
            lblQuestion1.BackColor = Color.ForestGreen;
            MediumAddition();
            resizer = new FormResizer(this);

            CenterPanel();
        }
        Random random = new Random();

        int num1;
        int num2;
        int result;
        int score = 0;
        void MediumAddition()
        {

            num1 = random.Next(30, 100);
            num2 = random.Next(30, 100);

            result = num1 + num2;

            lblQuestion1.Text = $"{num1} + {num2} = ?";
        }



        private void easy_addd_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {

            int userAnswer;

            if (int.TryParse(txtAnswer.Text, out userAnswer))
            {
                if (userAnswer == result)
                {
                    score++;
                    lblScore.Text = "Score: " + score;

                    lblResult.Text = "Correct!";

                    MediumAddition();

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
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }


        private void mediumadd_Load(object sender, EventArgs e)
        {

        }

        private void NextQuestion_Click(object sender, EventArgs e)
        {
            MediumAddition();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            lblQuestion1.Text = $"{num1} + {num2} = ?";

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }
    }
}
