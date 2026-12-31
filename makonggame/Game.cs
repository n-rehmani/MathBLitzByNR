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
    public partial class Game : Form
    {
        FormResizer resizer;
        int start1, start2, start3, start4;
        Random random=new Random();
        int score = 0;
        int live = 3;
        int num1, num2;
        int correctanswer;
        string operation;

         void gameopration()
        {
            int option=random.Next(1, 5);
            num1 = random.Next(1, 21);
            num2 = random.Next(1, 21);
            switch (option) {
                case 1:
                    operation = "+";
                        correctanswer = num1 + num2;

                    break;
                case 2:
                    operation = "-";
                    if (num1 < num2) { int temp = num1;
                        num1 = num2;num2 = temp;
                    }
                   correctanswer = num1 - num2;
                    break;
                case 3:
                    operation = "×";
                    correctanswer = num1 * num2;
                    break;
                case 4:
                    operation = "÷";

                    num2 = random.Next(1, 11);
                    correctanswer = random.Next(1, 11);
                    num1 = num2 * correctanswer;

                    break;


            }
            lblQuestion.Text = $"{num1} {operation} {num2} = ?";


        }
        void GenerateOptions()
        {
            List<int> options = new List<int>();

            // Add the correct answer
            options.Add(correctanswer);

            // Generate 3 different wrong answers
            while (options.Count < 4)
            {
                int wrongAnswer = random.Next(
                    0, Math.Max(correctanswer + 15, 20));

                if (!options.Contains(wrongAnswer))
                {
                    options.Add(wrongAnswer);
                }
            }

            // Shuffle the answers
            for (int i = 0; i < options.Count; i++)
            {
                int j = random.Next(0, 4);

                int temp = options[i];
                options[i] = options[j];
                options[j] = temp;
            }

            // Put answers on balloons
            label2.Text = options[0].ToString();
            label3.Text = options[1].ToString();
            label4.Text = options[2].ToString();
            label5.Text = options[3].ToString();
        }
        void ResetBalloons()
        {
            pictureBox1.Top = start1;
            pictureBox2.Top = start2;
            pictureBox3.Top = start3;
            pictureBox4.Top = start4;
        }
        void LoseLife()
        {
            live--;
            lbllives.Text = "lives" + live;

            if (live <= 0)
            {
                fallTimer.Stop();
                MessageBox.Show($"  GAME OVER! \n    Score:{score} ");
                this.Close();
                Strat strat=new Strat();
                strat.Show();
                return;
            }

            ResetBalloons();

            fallTimer.Start();
        }
        void SetupBalloonLabel(Label answer, PictureBox balloon)
        {
            answer.Parent = balloon;

            answer.Dock = DockStyle.Fill;
            answer.AutoSize = false;

            answer.BackColor = Color.Transparent;
            answer.TextAlign = ContentAlignment.MiddleCenter;

            answer.Font = new Font("Arial", 16, FontStyle.Bold);

            answer.BringToFront();
        }
        public Game()
        {
            InitializeComponent();
            SetupBalloonLabel(label2, pictureBox1);
            SetupBalloonLabel(label3, pictureBox2);
            SetupBalloonLabel(label4, pictureBox3);
            SetupBalloonLabel(label5, pictureBox4);
            resizer = new FormResizer(this);

            start1 = pictureBox1.Top;
            start2 = pictureBox2.Top;
            start3 = pictureBox3.Top;
            start4 = pictureBox4.Top;
            gameopration();
            GenerateOptions();
            fallTimer.Start();
            // Attach labels to balloons
            label2.Parent = pictureBox1;
            label3.Parent = pictureBox2;
            label4.Parent = pictureBox3;
            label5.Parent = pictureBox4;

            // Make labels transparent
            label2.BackColor = Color.Transparent;
            label3.BackColor = Color.Transparent;
            label4.BackColor = Color.Transparent;
            label5.BackColor = Color.Transparent;

            // Set label positions
            label2.Location = new Point(9, 28);
            label3.Location = new Point(9, 28);
            label4.Location = new Point(9, 28);
            label5.Location = new Point(9, 28);

            // Center the answer text
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label5.TextAlign = ContentAlignment.MiddleCenter;

            // Bring labels in front
            label2.BringToFront();
            label3.BringToFront();
            label4.BringToFront();
            label5.BringToFront();



            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(20, 35);
        }
            
        
       
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void playgame_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            CheckAnswer(label3);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            CheckAnswer(label4);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            CheckAnswer(label5);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            CheckAnswer(label3);
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            CheckAnswer(label4);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            CheckAnswer(label5);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            CheckAnswer(label2);
        }
        void CheckAnswer(Label selectedLabel)
        {
            fallTimer.Stop();

            int answer = Convert.ToInt32(selectedLabel.Text);

            if (answer == correctanswer)
            {
                score++;
                lblscore.Text = "Score :" + score;
                live = 3;

                gameopration();
                GenerateOptions();

                ResetBalloons();
                fallTimer.Start();
            }
            else
            {
                LoseLife();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Top += 4;
            pictureBox2.Top += 4;
            pictureBox3.Top += 4;
            pictureBox4.Top += 4;

            if (pictureBox1.Bottom >= pictureBox1.Parent.ClientSize.Height ||
                pictureBox2.Bottom >= pictureBox2.Parent.ClientSize.Height ||
                pictureBox3.Bottom >= pictureBox3.Parent.ClientSize.Height ||
                pictureBox4.Bottom >= pictureBox4.Parent.ClientSize.Height)
            {
                fallTimer.Stop();

                LoseLife();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            CheckAnswer(label2);

        }
    }
}
