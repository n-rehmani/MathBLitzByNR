using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace makonggame
{
    public partial class DivisionMedium : Form
    {
        FormResizer resizer;
        int score = 0;
        Random random = new Random();
        int num1;

  

        int num2;
        int result; private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        void mediumdivide()
        {

            num1 = random.Next(50, 1000);
            num2 = random.Next(20, 500);
            while (num1 % num2 != 0)
            {

                num1 = random.Next(50, 5000);

            }
            result = num1 / num2;


            lblQuestion1.Text = $"{num1} / {num2} = ?";
        }
        public DivisionMedium()
        {
            InitializeComponent();
            mediumdivide();
            CenterPanel();
            lblQuestion1.ForeColor = Color.Yellow;
            lblQuestion1.BackColor =   Color.ForestGreen;
            resizer = new FormResizer(this);

        }

        private void mediumdivision_Load(object sender, EventArgs e)
        {


            lblQuestion.ForeColor =  Color.FromArgb(244, 214, 160);


        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int userAnswer;

            if (int.TryParse(txtAnswer.Text, out userAnswer))
            {
                if (userAnswer == result)
                {
                    score++;
                    lblScore.Text = "Score: "+score;

                    lblResult.Text = "Correct!";

                    mediumdivide();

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
            mediumdivide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }

        private void lblQuestion_Click(object sender, EventArgs e)
        {

        }

        private void labelscore_Click(object sender, EventArgs e)
        {

        }

        private void lblQuestion1_Click(object sender, EventArgs e)
        {

        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void txtAnswer_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
