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
    public partial class Practice : Form
    {
        FormResizer resizer;
        

        string stringoperation;
        public Practice()
        {
            InitializeComponent();
            CenterPanel();
            resizer = new FormResizer(this);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Difficulty difficulty = new Difficulty();
            difficulty.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Difficulty difficulty = new Difficulty();
        
            difficulty.Show();
            this.Close();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Difficulty difficulty = new Difficulty();
            difficulty.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Difficulty difficulty = new Difficulty();
            difficulty.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Strat strat = new Strat();
            strat.Show();
            this.Close();
        }

        private void PRACTICEOPERATIONS_Load(object sender, EventArgs e)
        {

        }
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Difficulty diff = new Difficulty("Addition");
            diff.Show();
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Difficulty subdiff = new Difficulty("subtraction");
            subdiff.Show();
            this.Close();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {

            Difficulty multidiff = new Difficulty("multiplication");
            multidiff.Show();
            this.Close();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {

            Difficulty divdiff = new Difficulty("division");
            divdiff.Show();
            this.Close();
        }
    }
}
