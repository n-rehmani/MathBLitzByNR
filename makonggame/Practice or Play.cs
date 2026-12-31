using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace makonggame
{
    public partial class practice_form : Form
    {
        FormResizer resizer;
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        public practice_form()
        {
            InitializeComponent();
            CenterPanel();
            resizer = new FormResizer(this);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Strat frm=new Strat();
            frm.Show();
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Practice operations = new Practice();
            operations .Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void practice_form_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Practice prat= new Practice();
            prat.Show();
            this.Close();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Game gameplay = new Game();
            gameplay.Show();
            this.Close();
        }
    }
}
