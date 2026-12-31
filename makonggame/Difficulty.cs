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
    
    public partial class Difficulty : Form
    {
        FormResizer resizer;
        string selectedOperation = "";

        public Difficulty()
        {
            InitializeComponent();
            CenterPanel();
            resizer = new FormResizer(this);

        }

        public Difficulty(string operation) : this()
        {
            selectedOperation = operation;
        }

       
        private void button4_Click(object sender, EventArgs e)
        {
            Strat strat=new Strat();
            strat.Show();
            this.Close();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Difficulty_Load(object sender, EventArgs e)
        {

        }
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
      
            if (selectedOperation == "Addition")
            {
                easy_addd add = new easy_addd();
                add.Show();
            }
            else if (selectedOperation == "subtraction")
            {
                easysubb subb = new easysubb();
                subb.Show();
            }
            else if (selectedOperation == "multiplication")
            {
                MultiplicationEasy eassymultiply = new MultiplicationEasy();
                eassymultiply.Show();
            }
            else if (selectedOperation == "division")
            {
                DivisionEasy eassydivide = new DivisionEasy();
                eassydivide.Show();
            }


            this.Close();
        }
        

        private void button2_Click_1(object sender, EventArgs e)
        {

            if (selectedOperation == "Addition")
            {
                AdditionMedium mediumadd = new AdditionMedium();
                mediumadd.Show();

            }
            else if (selectedOperation == "subtraction")
            {
                SubtractionMedium subb = new SubtractionMedium();
                subb.Show();
            }
            else if (selectedOperation == "multiplication")
            {
                medium_multi mediummultiply = new medium_multi();
                mediummultiply.Show();
            }
            else if (selectedOperation == "division")
            {
                DivisionMedium mediumdiv = new DivisionMedium();
                mediumdiv.Show();
            }

            this.Close();
          
        }

        private void button3_Click_1(object sender, EventArgs e)
        {

            if (selectedOperation == "Addition")
            {
                HArd_addition hardadd = new HArd_addition();
                hardadd.Show();

            }
            else if (selectedOperation == "subtraction")
            {
                SubrtactionHard subb = new SubrtactionHard();
                subb.Show();
            }
            else if (selectedOperation == "multiplication")
            {
              MultiplicationHard hardmultiply = new MultiplicationHard();
                hardmultiply.Show();
            }
            else if (selectedOperation == "division")
            {
                DivisionHard harddiv = new DivisionHard();
                harddiv.Show();
            }


            this.Close();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {

            AdditionMedium mediumadd = new AdditionMedium();
            mediumadd.Show();
            this.Close();
        }
    }
}
