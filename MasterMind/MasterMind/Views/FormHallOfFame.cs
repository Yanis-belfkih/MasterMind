using System;
using System.Windows.Forms;

namespace MasterMind
{
    public partial class FormHallOfFame : Form
    {
        public FormHallOfFame()
        {
            InitializeComponent();
            LoadScores();
        }

        private void LoadScores()
        {
            var scores = ScoreManager.LoadScores();
            listBoxScores.Items.Clear();
            if (scores.Count == 0)
            {
                listBoxScores.Items.Add("Aucun score enregistré.");
            }
            else
            {
                foreach (var s in scores)
                {
                    listBoxScores.Items.Add(s);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
