using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SquidGame
{
    public partial class Form1 : Form
    {
        private bool isGreenLight = false;
        private bool playerMoving = false;
        private bool gameOver = false;
        private Random random = new Random();
        private int timeLeft = 60;
        private List<AIPlayer> aiPlayers = new List<AIPlayer>();
        private List<string> killed = new List<string>();
        private List<string> winners = new List<string>();
        private List<string> survivors = new List<string>();
        private bool playerKilled = false;
        private Timer aiMovementTimer;

        public Form1()
        {
            InitializeComponent();
            InitializePlayers();
            gameTimer.Start();
            countdownTimer.Start();
            
            aiMovementTimer = new Timer();
            aiMovementTimer.Interval = 100;
            aiMovementTimer.Tick += AiMovementTimer_Tick;
            aiMovementTimer.Start();
        }

        private void InitializePlayers()
        {
            for (int i = 1; i <= 10; i++)
            {
                aiPlayers.Add(new AIPlayer
                {
                    Name = "Player " + i,
                    Position = 50,
                    YPosition = 150 + (i * 20),
                    Speed = random.Next(3, 8),
                    NextMoveTime = random.Next(100, 1000)
                });
            }
        }

        private void AiMovementTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver) return;

            foreach (var ai in aiPlayers.Where(p => !p.IsDead && !p.HasWon))
            {
                ai.NextMoveTime -= 100;

                if (ai.NextMoveTime <= 0 && isGreenLight)
                {
                    int steps = random.Next(1, 4);
                    for (int i = 0; i < steps; i++)
                    {
                        ai.Position += ai.Speed;
                    }

                    if (ai.Position >= 700)
                    {
                        ai.HasWon = true;
                        winners.Add(ai.Name);
                    }

                    ai.NextMoveTime = random.Next(200, 1000);
                }
                else if (ai.NextMoveTime <= 0)
                {
                    ai.NextMoveTime = random.Next(200, 1000);
                }
            }

            this.Invalidate();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            isGreenLight = !isGreenLight;

            if (isGreenLight)
            {
                panelLight.BackColor = Color.Green;
                lblStatus.Text = "GREEN LIGHT!";
            }
            else
            {
                panelLight.BackColor = Color.Red;
                lblStatus.Text = "RED LIGHT!";

                if (playerMoving && !playerKilled)
                {
                    playerKilled = true;
                    killed.Add("YOU");
                }

                foreach (var ai in aiPlayers.Where(p => !p.IsDead && !p.HasWon))
                {
                    if (ai.NextMoveTime > ai.ReactionTime)
                    {
                        ai.IsDead = true;
                        killed.Add(ai.Name);
                    }
                }
            }

            gameTimer.Interval = random.Next(1000, 3000);
        }

        private void countdownTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTime.Text = "Time: " + timeLeft;

            if (timeLeft <= 0)
            {
                EndGame();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver || playerKilled) return;

            if (e.KeyCode == Keys.Right)
            {
                playerMoving = true;
                if (isGreenLight)
                {
                    pictureBoxPlayer.Left += 10;

                    if (pictureBoxPlayer.Left >= 700)
                    {
                        winners.Insert(0, "YOU");
                        playerKilled = true;
                        EndGame();
                    }
                }
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                playerMoving = false;
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var ai in aiPlayers)
            {
                Color color = ai.IsDead ? Color.Gray : (ai.HasWon ? Color.Gold : Color.Red);
                e.Graphics.FillRectangle(new SolidBrush(color), ai.Position, ai.YPosition, 20, 20);
            }

            e.Graphics.DrawLine(Pens.Black, 700, 0, 700, 450);
        }

        private void EndGame()
        {
            gameOver = true;
            gameTimer.Stop();
            countdownTimer.Stop();
            aiMovementTimer.Stop();

            foreach (var ai in aiPlayers.Where(p => !p.IsDead && !p.HasWon))
                survivors.Add(ai.Name);

            if (!playerKilled && pictureBoxPlayer.Left < 700)
                survivors.Insert(0, "YOU");

            lstResults.Visible = true;
            lstResults.Items.Add("=== GAME OVER ===");
            lstResults.Items.Add("");
            lstResults.Items.Add("WINNERS (Crossed finish line):");
            foreach (var w in winners)
                lstResults.Items.Add("  ✓ " + w);
            lstResults.Items.Add("");
            lstResults.Items.Add("KILLED (Moved on red):");
            foreach (var k in killed)
                lstResults.Items.Add("  ✗ " + k);
            lstResults.Items.Add("");
            lstResults.Items.Add("SURVIVORS (Didn't finish):");
            foreach (var s in survivors)
                lstResults.Items.Add("  - " + s);

            lblStatus.Text = "GAME OVER!";
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }
    }

    public class AIPlayer
    {
        public string Name { get; set; }
        public int Position { get; set; }
        public int YPosition { get; set; }
        public int Speed { get; set; }
        public int NextMoveTime { get; set; }
        public int ReactionTime { get; set; } = 150;
        public bool IsDead { get; set; }
        public bool HasWon { get; set; }
    }
}
