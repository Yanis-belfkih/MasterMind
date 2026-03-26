using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MasterMind
{
    public partial class Form1 : Form
    {
        Game game = new Game(8,4);
        public Form1()
        {
            InitializeComponent();
            game.Initialize();
            
        }
        
        private void playButton_Click(object sender, EventArgs e)
        {
            ColorsSlot played = new ColorsSlot(game.NbColors, game.NbColorsInSolution);
            played.AtPut(0, (int) this.numericUpDown1.Value);
            played.AtPut(1, (int)this.numericUpDown2.Value);
            played.AtPut(2, (int)this.numericUpDown3.Value);
            played.AtPut(3, (int)this.numericUpDown4.Value);

            game.Play(played);
            this.nbColorsWellPlacedLabel.Text = game.GetNbFoundWellPlaced().ToString();
            this.nbColorsBadlyPlacedLabel.Text = game.GetNbFoundBadlyPlaced().ToString();
        }

    }
}
