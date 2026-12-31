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
    public partial class SubtractionMedium : Form
    {

        FormResizer resizer;
        Random random = new Random();
        int num1;
        int score = 0;

        int max;
        int min;

        int num2;
        int result;
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        void mediumSUbtraction()
        {

            num1 = random.Next(30, 100);
            num2 = random.Next(30, 100);
            max = Math.Max(num1, num2);
            min = Math.Min(num1, num2);
            num1 = max; num2 = min;


            result = num1 - num2;

            lblQuestion1.Text = $"{num1} - {num2} = ?";
        }
        
        public SubtractionMedium()
        {
            InitializeComponent();
            mediumSUbtraction();
            CenterPanel();
            CenterPanel();
            lblQuestion1.ForeColor = Color.Yellow;
            lblQuestion1.BackColor = Color.ForestGreen;
            resizer = new FormResizer(this);

        }

        private void mediumsubb_Load(object sender, EventArgs e)
        {
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            int userAnswer;

            if (int.TryParse(txtAnswer.Text, out userAnswer))
            {
                if (userAnswer == result)
                {
                    score++;
                    lblScore.Text = "Score: " + score;

                    lblScore.Text = "Score: ";

                    lblResult.Text = "Correct!";

                    mediumSUbtraction();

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
            mediumSUbtraction();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Strat strat= new Strat();
            strat.Show();
            this.Close();
        }
    }
}
