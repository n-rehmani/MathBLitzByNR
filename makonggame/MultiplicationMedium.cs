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
    public partial class medium_multi : Form
    {
        FormResizer resizer;
        Random random = new Random();

        int num1;
        int score = 0;



        int num2;
        int result;
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        void mediummultiply()
        {

            num1 = random.Next(10, 25);
            num2 = random.Next(10, 25);


            result = (num1 * num2);

            lblQuestion1.Text = $"{num1} * {num2} = ?";
        }

        public medium_multi()
        {
            InitializeComponent();
            mediummultiply();
            CenterPanel();
            lblQuestion1.ForeColor = Color.Yellow;
            lblQuestion1.BackColor = Color.ForestGreen;
            resizer = new FormResizer(this);

            CenterPanel();
        }

        private void medium_multi_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            int username;
            if (int.TryParse(txtAnswer.Text, out username))
            {

                if (result == username)
                {
                    score++;
                    labelscore.Text = "score" + score;
                    
                    lblResult.Text = "correct";
                    mediummultiply();
                    txtAnswer.Clear();


                }
                else
                {
                    lblResult.Text = "Wrong. Tryagain";


                }

            }
            else
            {
                lblResult.Text = "please enter number";
            }
        }

        private void NextQuestion_Click(object sender, EventArgs e)
        {
            mediummultiply();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }
    }
}
