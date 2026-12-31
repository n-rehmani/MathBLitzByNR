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


    public partial class easy_addd : Form
    {
        FormResizer resizer;
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        public easy_addd()
{
    InitializeComponent();
            CenterPanel();
            lblQuestion1.ForeColor = Color.Yellow;
            lblQuestion1.BackColor = Color.ForestGreen;
            EasyAdittion();
            CenterPanel();
            resizer = new FormResizer(this);

        }
        Random random = new Random();

        int num1;
        
        int num2;
        int result;
        int score = 0;
        void EasyAdittion()
        {

            num1 = random.Next(1, 25);
            num2 = random.Next(1, 25);
          
          
            result = num1 + num2;

            lblQuestion1.Text = $"{num1} + {num2} = ?";
        }
       
   

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            EasyAdittion();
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

                    lblResult.Text = "Correct!";

                    EasyAdittion();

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

        private void easy_addd_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            lblQuestion1.Text = $"{num1} + {num2} = ?";
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
    }

