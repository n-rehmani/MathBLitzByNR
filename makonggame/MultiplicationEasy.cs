using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace makonggame
{
    public partial class MultiplicationEasy : Form
    {
        FormResizer resizer;
        Random random = new Random();
        int num1;
       
    

        int num2;
        int result;
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        void Easymultiply()
        {

            num1 = random.Next(1, 10);
            num2 = random.Next(1, 10);
           

            result = (num1 * num2);

            lblQuestion1.Text = $"{num1} * {num2} = ?";
        }
        public MultiplicationEasy()
        {
            InitializeComponent();Easymultiply();CenterPanel(); resizer = new FormResizer(this);

        }

        private void eassymultiply_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int username ;
            if (int.TryParse(txtAnswer.Text, out username))
            {

                if (result == username)
                {
                    lblResult.Text = "correct";
                    Easymultiply();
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
            Easymultiply();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }
    }
}
