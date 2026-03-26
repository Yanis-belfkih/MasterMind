using System;
using System.Windows.Forms;

namespace MasterMind
{
    public partial class FormConfig : Form
    {
        public string PlayerName { get; private set; } = string.Empty;

        public FormConfig()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPseudo.Text))
            {
                MessageBox.Show("Veuillez entrer un pseudo.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PlayerName = txtPseudo.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
