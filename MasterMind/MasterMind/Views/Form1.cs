using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterMind
{
    public partial class Form1 : Form
    {
        private GameController _controller;
        
        private Color[] colorPalette = new Color[] 
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow, 
            Color.Orange, Color.Purple, Color.Cyan, Color.Pink
        };
        
        private Button[] slotButtons;
        private Button[] paletteButtons;
        
        private int selectedSlot = -1;
        private int[] currentColors = new int[4] { -1, -1, -1, -1 };
        private bool[] isJokerLocked = new bool[4] { false, false, false, false };
        
        private int timeElapsed = 0;

        public Form1(GameController controller)
        {
            InitializeComponent();
            
            _controller = controller;
            this.Text = $"MasterMind - Joueur : {_controller.PlayerName}";
            
            InitializeCustomUI();
            
            this.gameTimer.Start();
        }

        private void InitializeCustomUI()
        {
            slotButtons = new Button[] { btnSlot1, btnSlot2, btnSlot3, btnSlot4 };
            foreach (var slot in slotButtons)
            {
                slot.Click += Slot_Click;
            }

            paletteButtons = new Button[] { btnCol1, btnCol2, btnCol3, btnCol4, btnCol5, btnCol6, btnCol7, btnCol8 };
            for (int i = 0; i < paletteButtons.Length; i++)
            {
                paletteButtons[i].BackColor = colorPalette[i];
                paletteButtons[i].Tag = i;
                paletteButtons[i].Click += Palette_Click;
            }
            lblEssaisRestants.Text = "Essais restants : " + _controller.NbTries;

            Button btnHoF = new Button {
                Text = "🏆 Classement",
                Location = new Point(380, 356),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.LightYellow,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnHoF.Click += (s, ev) => new FormHallOfFame().ShowDialog();
            this.Controls.Add(btnHoF);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            timeElapsed++;
            int minutes = timeElapsed / 60;
            int seconds = timeElapsed % 60;
            lblChrono.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            Button clickedSlot = sender as Button;
            if (clickedSlot == null || !clickedSlot.Enabled) return;

            int index = Array.IndexOf(slotButtons, clickedSlot);
            if (isJokerLocked[index]) return;

            selectedSlot = index;

            foreach (var slot in slotButtons)
            {
                if (slot.Enabled && !isJokerLocked[Array.IndexOf(slotButtons, slot)])
                    slot.FlatAppearance.BorderSize = 1;
            }
            clickedSlot.FlatAppearance.BorderSize = 3;
            clickedSlot.FlatAppearance.BorderColor = Color.Black;
        }

        private void Palette_Click(object sender, EventArgs e)
        {
            if (selectedSlot == -1 || isJokerLocked[selectedSlot]) return;

            Button clickedColor = sender as Button;
            int colorIndex = (int)clickedColor.Tag;

            currentColors[selectedSlot] = colorIndex;
            slotButtons[selectedSlot].BackColor = colorPalette[colorIndex];
        }

        private void UpdateTryDisplay()
        {
            lblEssaisRestants.Text = "Essais restants : " + _controller.NbTries;
        }

        private void AddHistoryRow(int[] colors, int wellPlaced, int badlyPlaced)
        {
            Panel row = new Panel {
                Height = 65,  // Increased height for more spacing between rows
                Dock = DockStyle.Bottom,
                Padding = new Padding(5)
            };
            
            for(int i = 0; i < 4; i++)
            {
                Button c = new Button {
                    Size = new Size(40, 40),
                    Location = new Point(100 + (i * 46), 12), // Adjusted X for wider container and Y for centering in 65 height
                    BackColor = colorPalette[colors[i]],
                    Enabled = false,
                    FlatStyle = FlatStyle.Flat
                };
                row.Controls.Add(c);
            }
            
            Label lblRes = new Label {
                Text = $"(✔ {wellPlaced} | ✖ {badlyPlaced})",
                AutoSize = true,
                Location = new Point(100 + (4 * 46) + 10, 20), // Adjusted X and Y to match new button locations
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = wellPlaced == 4 ? Color.Green : Color.Black
            };
            row.Controls.Add(lblRes);
            
            pnlHistory.Controls.Add(row);
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                if (currentColors[i] == -1)
                {
                    MessageBox.Show("Veuillez remplir toutes les cases !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var result = _controller.PlayTurn(currentColors);
            int wellPlaced = result.Item1;
            int badlyPlaced = result.Item2;
            bool isFinished = result.Item3;
            bool isWin = result.Item4;
            
            AddHistoryRow(currentColors, wellPlaced, badlyPlaced);
            
            UpdateTryDisplay();

            if (isFinished)
            {
                EndGame(isWin);
            }
            else
            {
                ResetSlotsForNextTry();
            }
        }

        private void ResetSlotsForNextTry()
        {
            selectedSlot = -1;
            for (int i = 0; i < 4; i++)
            {
                if (!isJokerLocked[i])
                {
                    currentColors[i] = -1;
                    slotButtons[i].BackColor = Color.LightGray;
                    slotButtons[i].FlatAppearance.BorderSize = 1;
                    slotButtons[i].FlatAppearance.BorderColor = Color.Gray;
                }
            }
        }

        private void btnJoker_Click(object sender, EventArgs e)
        {
            btnJoker.Enabled = false;

            if (!_controller.ConsumeJokerAttempt())
            {
                MessageBox.Show("Vous n'avez plus d'essais !", "Joker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateTryDisplay();

            int targetIndex = -1;
            Random rand = new Random();
            int[] availableSlots = new int[4];
            int count = 0;
            for (int i = 0; i < 4; i++)
            {
                if (!isJokerLocked[i])
                {
                    availableSlots[count++] = i;
                }
            }

            if (count > 0)
            {
                targetIndex = availableSlots[rand.Next(count)];
                isJokerLocked[targetIndex] = true;
                
                int correctColorId = _controller.GetSolutionColorAt(targetIndex);
                currentColors[targetIndex] = correctColorId;
                
                slotButtons[targetIndex].BackColor = colorPalette[correctColorId];
                slotButtons[targetIndex].Enabled = false;
                slotButtons[targetIndex].Text = "🔒";
                slotButtons[targetIndex].ForeColor = Color.White;
                slotButtons[targetIndex].Font = new Font("Segoe UI", 12, FontStyle.Bold);

                if (selectedSlot == targetIndex)
                {
                    selectedSlot = -1;
                }
            }

            if (_controller.IsFinished())
            {
                EndGame(false); // Le passage forcé en "fini" après un joker sans être victorieux équivaut à une défaite locale
            }
        }

        private void EndGame(bool isWin)
        {
            gameTimer.Stop();

            if (isWin)
            {
                int attemptsUsed = _controller.GetAttemptsUsed();
                MessageBox.Show($"Félicitations {_controller.PlayerName} !\nVous avez gagné en {timeElapsed} secondes avec {attemptsUsed} essais.", "Victoire", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _controller.SaveScore(timeElapsed);
                
                var hallOfFame = new FormHallOfFame();
                hallOfFame.ShowDialog();
            }
            else
            {
                MessageBox.Show("Dommage, vous avez perdu...", "Défaite", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Close();
        }
    }
}
