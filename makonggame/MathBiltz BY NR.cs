using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace makonggame
{
    public partial class Strat : Form
    {
        string filePath;

        FormResizer resizer;
        private void CenterPanel()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
        public Strat()
        {
            InitializeComponent();
            string folder = Path.Combine(
                 Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                 "MathBlitz");
           

            Directory.CreateDirectory(folder); filePath = Path.Combine(folder, "Username.txt");
            CenterPanel();
            resizer = new FormResizer(this);
            if (File.Exists(filePath))
            {
                string username = File.ReadAllText(filePath);

                lblWelcome.Text = "Welcome, " + username;
            }
            else
            {
                lblWelcome.Text = "Welcome!";
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            practice_form practice = new practice_form();
            practice.Show();
            this.Hide();
            

        }

        private void btnSaveUsername_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text;

            if (username == "")
            {
                MessageBox.Show("Please enter your username!");
            }
            else
            {
                File.WriteAllText(filePath, username);
                lblWelcome.Text = "Welcome, " + username;



                MessageBox.Show("Username saved successfully!");
            }

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
