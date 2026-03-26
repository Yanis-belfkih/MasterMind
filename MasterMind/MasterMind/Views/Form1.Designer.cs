namespace MasterMind
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnHoF = new System.Windows.Forms.Button();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.lblChrono = new System.Windows.Forms.Label();
            this.lblEssaisRestants = new System.Windows.Forms.Label();
            this.btnJoker = new System.Windows.Forms.Button();
            this.btnSlot1 = new System.Windows.Forms.Button();
            this.btnSlot2 = new System.Windows.Forms.Button();
            this.btnSlot3 = new System.Windows.Forms.Button();
            this.btnSlot4 = new System.Windows.Forms.Button();
            this.btnCol1 = new System.Windows.Forms.Button();
            this.btnCol2 = new System.Windows.Forms.Button();
            this.btnCol3 = new System.Windows.Forms.Button();
            this.btnCol4 = new System.Windows.Forms.Button();
            this.btnCol5 = new System.Windows.Forms.Button();
            this.btnCol6 = new System.Windows.Forms.Button();
            this.btnCol7 = new System.Windows.Forms.Button();
            this.btnCol8 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPlay
            // 
            this.btnPlay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPlay.BackColor = System.Drawing.Color.ForestGreen;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPlay.ForeColor = System.Drawing.Color.White;
            this.btnPlay.Location = new System.Drawing.Point(380, 400);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(120, 48);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "Jouer";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnHoF
            // 
            this.btnHoF.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHoF.BackColor = System.Drawing.Color.LightYellow;
            this.btnHoF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoF.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnHoF.Location = new System.Drawing.Point(380, 356);
            this.btnHoF.Name = "btnHoF";
            this.btnHoF.Size = new System.Drawing.Size(120, 35);
            this.btnHoF.TabIndex = 20;
            this.btnHoF.Text = "🏆 Classement";
            this.btnHoF.UseVisualStyleBackColor = false;
            this.btnHoF.Click += new System.EventHandler(this.btnHoF_Click);
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // lblChrono
            // 
            this.lblChrono.AutoSize = true;
            this.lblChrono.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChrono.Location = new System.Drawing.Point(220, 18);
            this.lblChrono.Name = "lblChrono";
            this.lblChrono.Size = new System.Drawing.Size(107, 37);
            this.lblChrono.TabIndex = 10;
            this.lblChrono.Text = "00:00";
            // 
            // lblEssaisRestants
            // 
            this.lblEssaisRestants.AutoSize = true;
            this.lblEssaisRestants.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblEssaisRestants.Location = new System.Drawing.Point(12, 18);
            this.lblEssaisRestants.Name = "lblEssaisRestants";
            this.lblEssaisRestants.Size = new System.Drawing.Size(133, 21);
            this.lblEssaisRestants.TabIndex = 11;
            this.lblEssaisRestants.Text = "Essais restants : ";
            // 
            // btnJoker
            // 
            this.btnJoker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnJoker.BackColor = System.Drawing.Color.Gold;
            this.btnJoker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJoker.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnJoker.Location = new System.Drawing.Point(420, 18);
            this.btnJoker.Name = "btnJoker";
            this.btnJoker.Size = new System.Drawing.Size(95, 37);
            this.btnJoker.TabIndex = 12;
            this.btnJoker.Text = "🃏 Joker";
            this.btnJoker.UseVisualStyleBackColor = false;
            this.btnJoker.Click += new System.EventHandler(this.btnJoker_Click);
            // 
            // btnSlot1
            // 
            this.btnSlot1.BackColor = System.Drawing.Color.LightGray;
            this.btnSlot1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSlot1.Location = new System.Drawing.Point(21, 36);
            this.btnSlot1.Name = "btnSlot1";
            this.btnSlot1.Size = new System.Drawing.Size(48, 48);
            this.btnSlot1.TabIndex = 13;
            this.btnSlot1.UseVisualStyleBackColor = false;
            // 
            // btnSlot2
            // 
            this.btnSlot2.BackColor = System.Drawing.Color.LightGray;
            this.btnSlot2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSlot2.Location = new System.Drawing.Point(85, 36);
            this.btnSlot2.Name = "btnSlot2";
            this.btnSlot2.Size = new System.Drawing.Size(48, 48);
            this.btnSlot2.TabIndex = 14;
            this.btnSlot2.UseVisualStyleBackColor = false;
            // 
            // btnSlot3
            // 
            this.btnSlot3.BackColor = System.Drawing.Color.LightGray;
            this.btnSlot3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSlot3.Location = new System.Drawing.Point(149, 36);
            this.btnSlot3.Name = "btnSlot3";
            this.btnSlot3.Size = new System.Drawing.Size(48, 48);
            this.btnSlot3.TabIndex = 15;
            this.btnSlot3.UseVisualStyleBackColor = false;
            // 
            // btnSlot4
            // 
            this.btnSlot4.BackColor = System.Drawing.Color.LightGray;
            this.btnSlot4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSlot4.Location = new System.Drawing.Point(213, 36);
            this.btnSlot4.Name = "btnSlot4";
            this.btnSlot4.Size = new System.Drawing.Size(48, 48);
            this.btnSlot4.TabIndex = 16;
            this.btnSlot4.UseVisualStyleBackColor = false;
            // 
            // btnCol1
            // 
            this.btnCol1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol1.Location = new System.Drawing.Point(18, 35);
            this.btnCol1.Name = "btnCol1";
            this.btnCol1.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol2
            // 
            this.btnCol2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol2.Location = new System.Drawing.Point(64, 35);
            this.btnCol2.Name = "btnCol2";
            this.btnCol2.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol3
            // 
            this.btnCol3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol3.Location = new System.Drawing.Point(110, 35);
            this.btnCol3.Name = "btnCol3";
            this.btnCol3.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol4
            // 
            this.btnCol4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol4.Location = new System.Drawing.Point(156, 35);
            this.btnCol4.Name = "btnCol4";
            this.btnCol4.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol5
            // 
            this.btnCol5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol5.Location = new System.Drawing.Point(202, 35);
            this.btnCol5.Name = "btnCol5";
            this.btnCol5.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol6
            // 
            this.btnCol6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol6.Location = new System.Drawing.Point(248, 35);
            this.btnCol6.Name = "btnCol6";
            this.btnCol6.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol7
            // 
            this.btnCol7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol7.Location = new System.Drawing.Point(294, 35);
            this.btnCol7.Name = "btnCol7";
            this.btnCol7.Size = new System.Drawing.Size(40, 40);
            // 
            // btnCol8
            // 
            this.btnCol8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCol8.Location = new System.Drawing.Point(340, 35);
            this.btnCol8.Name = "btnCol8";
            this.btnCol8.Size = new System.Drawing.Size(40, 40);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Controls.Add(this.btnSlot1);
            this.groupBox1.Controls.Add(this.btnSlot2);
            this.groupBox1.Controls.Add(this.btnSlot3);
            this.groupBox1.Controls.Add(this.btnSlot4);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox1.Location = new System.Drawing.Point(60, 356);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(288, 107);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ligne en cours";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Controls.Add(this.btnCol1);
            this.groupBox2.Controls.Add(this.btnCol2);
            this.groupBox2.Controls.Add(this.btnCol3);
            this.groupBox2.Controls.Add(this.btnCol4);
            this.groupBox2.Controls.Add(this.btnCol5);
            this.groupBox2.Controls.Add(this.btnCol6);
            this.groupBox2.Controls.Add(this.btnCol7);
            this.groupBox2.Controls.Add(this.btnCol8);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox2.Location = new System.Drawing.Point(75, 485);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(390, 86);
            this.groupBox2.TabIndex = 18;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Palette (cliquez pour assigner)";
            // 
            // pnlHistory
            // 
            this.pnlHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHistory.AutoScroll = true;
            this.pnlHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHistory.Location = new System.Drawing.Point(12, 69);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Size = new System.Drawing.Size(516, 273);
            this.pnlHistory.TabIndex = 19;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(540, 590);
            this.Controls.Add(this.pnlHistory);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnJoker);
            this.Controls.Add(this.lblEssaisRestants);
            this.Controls.Add(this.lblChrono);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnHoF);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(556, 629);
            this.MaximizeBox = true;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MasterMind";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnHoF;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Label lblChrono;
        private System.Windows.Forms.Label lblEssaisRestants;
        private System.Windows.Forms.Button btnJoker;
        private System.Windows.Forms.Button btnSlot1;
        private System.Windows.Forms.Button btnSlot2;
        private System.Windows.Forms.Button btnSlot3;
        private System.Windows.Forms.Button btnSlot4;
        private System.Windows.Forms.Button btnCol1;
        private System.Windows.Forms.Button btnCol2;
        private System.Windows.Forms.Button btnCol3;
        private System.Windows.Forms.Button btnCol4;
        private System.Windows.Forms.Button btnCol5;
        private System.Windows.Forms.Button btnCol6;
        private System.Windows.Forms.Button btnCol7;
        private System.Windows.Forms.Button btnCol8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel pnlHistory;
    }
}