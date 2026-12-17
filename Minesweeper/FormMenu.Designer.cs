namespace Minesweeper
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            btnEasy = new Button();
            btnMedium = new Button();
            btnHard = new Button();
            btnExtreme = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(100, 180, 255);
            label1.Location = new Point(51, 12);
            label1.Name = "label1";
            label1.Size = new Size(311, 39);
            label1.TabIndex = 0;
            label1.Text = "💣 MINESWEEPER";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.FromArgb(190, 200, 220);
            label2.Location = new Point(112, 51);
            label2.Name = "label2";
            label2.Size = new Size(165, 25);
            label2.TabIndex = 1;
            label2.Text = "Choose difficulty:";
            // 
            // btnEasy
            // 
            btnEasy.BackColor = Color.ForestGreen;
            btnEasy.Cursor = Cursors.Hand;
            btnEasy.FlatStyle = FlatStyle.Flat;
            btnEasy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnEasy.ForeColor = Color.White;
            btnEasy.Location = new Point(51, 127);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(116, 97);
            btnEasy.TabIndex = 2;
            btnEasy.Text = "EASY (9x9 • 10 mines)";
            btnEasy.UseVisualStyleBackColor = false;
            btnEasy.Click += btnEasy_Click;
            // 
            // btnMedium
            // 
            btnMedium.BackColor = Color.Orange;
            btnMedium.Cursor = Cursors.Hand;
            btnMedium.FlatStyle = FlatStyle.Flat;
            btnMedium.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnMedium.ForeColor = Color.White;
            btnMedium.Location = new Point(227, 127);
            btnMedium.Name = "btnMedium";
            btnMedium.Size = new Size(116, 97);
            btnMedium.TabIndex = 3;
            btnMedium.Text = "MEDIUM (12x12 • 25 mines)";
            btnMedium.UseVisualStyleBackColor = false;
            btnMedium.Click += btnMedium_Click;
            // 
            // btnHard
            // 
            btnHard.BackColor = Color.Chocolate;
            btnHard.Cursor = Cursors.Hand;
            btnHard.FlatStyle = FlatStyle.Flat;
            btnHard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnHard.ForeColor = Color.White;
            btnHard.Location = new Point(51, 252);
            btnHard.Name = "btnHard";
            btnHard.Size = new Size(116, 97);
            btnHard.TabIndex = 4;
            btnHard.Text = "HARD (16x16 • 40 mines)";
            btnHard.UseVisualStyleBackColor = false;
            btnHard.Click += btnHard_Click;
            // 
            // btnExtreme
            // 
            btnExtreme.BackColor = Color.DarkRed;
            btnExtreme.FlatStyle = FlatStyle.Flat;
            btnExtreme.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnExtreme.ForeColor = Color.White;
            btnExtreme.Location = new Point(227, 252);
            btnExtreme.Name = "btnExtreme";
            btnExtreme.Size = new Size(116, 97);
            btnExtreme.TabIndex = 5;
            btnExtreme.Text = "EXTREME (20x20 • 80 mines)";
            btnExtreme.UseVisualStyleBackColor = false;
            btnExtreme.Click += btnExtreme_Click;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(24, 27, 35);
            ClientSize = new Size(406, 432);
            Controls.Add(btnExtreme);
            Controls.Add(btnHard);
            Controls.Add(btnMedium);
            Controls.Add(btnEasy);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Minesweeper - Menu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnEasy;
        private Button btnMedium;
        private Button btnHard;
        private Button btnExtreme;
    }
}