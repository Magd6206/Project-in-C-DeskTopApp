namespace FruitMemory
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.labPic = new System.Windows.Forms.Label();
            this.labMatch = new System.Windows.Forms.Label();
            this.lbTurn = new System.Windows.Forms.Label();
            this.lbplayer = new System.Windows.Forms.Label();
            this.lbWinner = new System.Windows.Forms.Label();
            this.lbProgress = new System.Windows.Forms.Label();
            this.btnrestart = new System.Windows.Forms.Button();
            this.btnclos = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labPic
            // 
            this.labPic.AutoSize = true;
            this.labPic.Font = new System.Drawing.Font("Monotype Corsiva", 45F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPic.ForeColor = System.Drawing.Color.Yellow;
            this.labPic.Location = new System.Drawing.Point(550, 9);
            this.labPic.Name = "labPic";
            this.labPic.Size = new System.Drawing.Size(113, 72);
            this.labPic.TabIndex = 0;
            this.labPic.Text = "Pic ";
            // 
            // labMatch
            // 
            this.labMatch.AutoSize = true;
            this.labMatch.Font = new System.Drawing.Font("Monotype Corsiva", 45F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labMatch.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.labMatch.Location = new System.Drawing.Point(647, 9);
            this.labMatch.Name = "labMatch";
            this.labMatch.Size = new System.Drawing.Size(175, 72);
            this.labMatch.TabIndex = 2;
            this.labMatch.Text = "Match";
            // 
            // lbTurn
            // 
            this.lbTurn.AutoSize = true;
            this.lbTurn.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTurn.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lbTurn.Location = new System.Drawing.Point(61, 249);
            this.lbTurn.Name = "lbTurn";
            this.lbTurn.Size = new System.Drawing.Size(119, 42);
            this.lbTurn.TabIndex = 3;
            this.lbTurn.Text = "Turn :";
            // 
            // lbplayer
            // 
            this.lbplayer.AutoSize = true;
            this.lbplayer.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbplayer.ForeColor = System.Drawing.Color.Yellow;
            this.lbplayer.Location = new System.Drawing.Point(79, 304);
            this.lbplayer.Name = "lbplayer";
            this.lbplayer.Size = new System.Drawing.Size(139, 42);
            this.lbplayer.TabIndex = 4;
            this.lbplayer.Text = "Player1";
            // 
            // lbWinner
            // 
            this.lbWinner.AutoSize = true;
            this.lbWinner.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWinner.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lbWinner.Location = new System.Drawing.Point(60, 357);
            this.lbWinner.Name = "lbWinner";
            this.lbWinner.Size = new System.Drawing.Size(158, 42);
            this.lbWinner.TabIndex = 5;
            this.lbWinner.Text = "Winner :";
            // 
            // lbProgress
            // 
            this.lbProgress.AutoSize = true;
            this.lbProgress.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProgress.ForeColor = System.Drawing.Color.Yellow;
            this.lbProgress.Location = new System.Drawing.Point(79, 421);
            this.lbProgress.Name = "lbProgress";
            this.lbProgress.Size = new System.Drawing.Size(195, 42);
            this.lbProgress.TabIndex = 6;
            this.lbProgress.Text = "In Progress";
            // 
            // btnrestart
            // 
            this.btnrestart.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnrestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnrestart.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrestart.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnrestart.Location = new System.Drawing.Point(19, 613);
            this.btnrestart.Name = "btnrestart";
            this.btnrestart.Size = new System.Drawing.Size(131, 47);
            this.btnrestart.TabIndex = 7;
            this.btnrestart.Text = "ReStart Game";
            this.btnrestart.UseVisualStyleBackColor = false;
            this.btnrestart.Click += new System.EventHandler(this.btnrestart_Click);
            // 
            // btnclos
            // 
            this.btnclos.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnclos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclos.Font = new System.Drawing.Font("Monotype Corsiva", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclos.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnclos.Location = new System.Drawing.Point(188, 613);
            this.btnclos.Name = "btnclos";
            this.btnclos.Size = new System.Drawing.Size(131, 47);
            this.btnclos.TabIndex = 8;
            this.btnclos.Text = "Close Game";
            this.btnclos.UseVisualStyleBackColor = false;
            this.btnclos.Click += new System.EventHandler(this.btnclos_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button2.Location = new System.Drawing.Point(425, 170);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 103);
            this.button2.TabIndex = 9;
            this.button2.Tag = "?";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::FruitMemory.Properties.Resources.ChatGPT_Image_Feb_1__2026__02_01_19_PM__1_;
            this.pictureBox1.Location = new System.Drawing.Point(-24, -5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(292, 251);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button3.Location = new System.Drawing.Point(425, 314);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(150, 103);
            this.button3.TabIndex = 10;
            this.button3.Tag = "?";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Transparent;
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button4.Location = new System.Drawing.Point(643, 170);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(150, 103);
            this.button4.TabIndex = 11;
            this.button4.Tag = "?";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Transparent;
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button5.Location = new System.Drawing.Point(659, 314);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(150, 103);
            this.button5.TabIndex = 12;
            this.button5.Tag = "?";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.Transparent;
            this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button6.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button6.Location = new System.Drawing.Point(425, 481);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(150, 103);
            this.button6.TabIndex = 13;
            this.button6.Tag = "?";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.Transparent;
            this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button7.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button7.Location = new System.Drawing.Point(659, 481);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(150, 103);
            this.button7.TabIndex = 14;
            this.button7.Tag = "?";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button_Click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.Transparent;
            this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button8.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button8.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button8.Location = new System.Drawing.Point(855, 170);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(150, 103);
            this.button8.TabIndex = 15;
            this.button8.Tag = "?";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button_Click);
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.Transparent;
            this.button9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button9.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button9.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button9.Location = new System.Drawing.Point(855, 314);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(150, 103);
            this.button9.TabIndex = 16;
            this.button9.Tag = "?";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button_Click);
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.Color.Transparent;
            this.button10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button10.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button10.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button10.Image = global::FruitMemory.Properties.Resources.question_mark_96;
            this.button10.Location = new System.Drawing.Point(855, 481);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(150, 103);
            this.button10.TabIndex = 17;
            this.button10.Tag = "?";
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Click += new System.EventHandler(this.button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1113, 672);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnclos);
            this.Controls.Add(this.btnrestart);
            this.Controls.Add(this.lbProgress);
            this.Controls.Add(this.lbWinner);
            this.Controls.Add(this.lbplayer);
            this.Controls.Add(this.lbTurn);
            this.Controls.Add(this.labMatch);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labPic);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Pic Match";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labPic;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labMatch;
        private System.Windows.Forms.Label lbTurn;
        private System.Windows.Forms.Label lbplayer;
        private System.Windows.Forms.Label lbWinner;
        private System.Windows.Forms.Label lbProgress;
        private System.Windows.Forms.Button btnrestart;
        private System.Windows.Forms.Button btnclos;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
    }
}

