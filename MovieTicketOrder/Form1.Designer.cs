namespace MovieTicketOrder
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
            this.label1 = new System.Windows.Forms.Label();
            this.gbTypeMove = new System.Windows.Forms.GroupBox();
            this.rdKids = new System.Windows.Forms.RadioButton();
            this.rdDrama = new System.Windows.Forms.RadioButton();
            this.rdAction = new System.Windows.Forms.RadioButton();
            this.gbSchowTime = new System.Windows.Forms.GroupBox();
            this.rdNight = new System.Windows.Forms.RadioButton();
            this.rdMorning = new System.Windows.Forms.RadioButton();
            this.rdAfterNoon = new System.Windows.Forms.RadioButton();
            this.gbChairType = new System.Windows.Forms.GroupBox();
            this.rdVIP = new System.Windows.Forms.RadioButton();
            this.rdNormal = new System.Windows.Forms.RadioButton();
            this.gbAdditions = new System.Windows.Forms.GroupBox();
            this.chbGlasses = new System.Windows.Forms.CheckBox();
            this.chbIceDrink = new System.Windows.Forms.CheckBox();
            this.chbPopCorn = new System.Windows.Forms.CheckBox();
            this.btnRevers = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.gbOrderSummary = new System.Windows.Forms.GroupBox();
            this.lbPrice = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lbadditions = new System.Windows.Forms.Label();
            this.lbchairtype = new System.Windows.Forms.Label();
            this.lbshowtime = new System.Windows.Forms.Label();
            this.lbTypeMovie = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.gbTypeMove.SuspendLayout();
            this.gbSchowTime.SuspendLayout();
            this.gbChairType.SuspendLayout();
            this.gbAdditions.SuspendLayout();
            this.gbOrderSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.label1.Location = new System.Drawing.Point(221, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(339, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Movie Ticket Order";
            // 
            // gbTypeMove
            // 
            this.gbTypeMove.Controls.Add(this.rdKids);
            this.gbTypeMove.Controls.Add(this.rdDrama);
            this.gbTypeMove.Controls.Add(this.rdAction);
            this.gbTypeMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTypeMove.Location = new System.Drawing.Point(39, 96);
            this.gbTypeMove.Name = "gbTypeMove";
            this.gbTypeMove.Size = new System.Drawing.Size(200, 124);
            this.gbTypeMove.TabIndex = 1;
            this.gbTypeMove.TabStop = false;
            this.gbTypeMove.Text = "Type Movie";
            // 
            // rdKids
            // 
            this.rdKids.AutoSize = true;
            this.rdKids.Location = new System.Drawing.Point(6, 80);
            this.rdKids.Name = "rdKids";
            this.rdKids.Size = new System.Drawing.Size(59, 22);
            this.rdKids.TabIndex = 2;
            this.rdKids.TabStop = true;
            this.rdKids.Tag = "6";
            this.rdKids.Text = "Kids";
            this.rdKids.UseVisualStyleBackColor = true;
            this.rdKids.CheckedChanged += new System.EventHandler(this.rdKids_CheckedChanged);
            // 
            // rdDrama
            // 
            this.rdDrama.AutoSize = true;
            this.rdDrama.Location = new System.Drawing.Point(6, 52);
            this.rdDrama.Name = "rdDrama";
            this.rdDrama.Size = new System.Drawing.Size(76, 22);
            this.rdDrama.TabIndex = 1;
            this.rdDrama.TabStop = true;
            this.rdDrama.Tag = "8";
            this.rdDrama.Text = "Drama";
            this.rdDrama.UseVisualStyleBackColor = true;
            this.rdDrama.CheckedChanged += new System.EventHandler(this.rdDrama_CheckedChanged);
            // 
            // rdAction
            // 
            this.rdAction.AutoSize = true;
            this.rdAction.Location = new System.Drawing.Point(7, 24);
            this.rdAction.Name = "rdAction";
            this.rdAction.Size = new System.Drawing.Size(73, 22);
            this.rdAction.TabIndex = 0;
            this.rdAction.TabStop = true;
            this.rdAction.Tag = "10";
            this.rdAction.Text = "Action";
            this.rdAction.UseVisualStyleBackColor = true;
            this.rdAction.CheckedChanged += new System.EventHandler(this.rdAction_CheckedChanged);
            // 
            // gbSchowTime
            // 
            this.gbSchowTime.Controls.Add(this.rdNight);
            this.gbSchowTime.Controls.Add(this.rdMorning);
            this.gbSchowTime.Controls.Add(this.rdAfterNoon);
            this.gbSchowTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSchowTime.Location = new System.Drawing.Point(39, 237);
            this.gbSchowTime.Name = "gbSchowTime";
            this.gbSchowTime.Size = new System.Drawing.Size(200, 124);
            this.gbSchowTime.TabIndex = 2;
            this.gbSchowTime.TabStop = false;
            this.gbSchowTime.Text = "SchowTime";
            // 
            // rdNight
            // 
            this.rdNight.AutoSize = true;
            this.rdNight.Location = new System.Drawing.Point(6, 80);
            this.rdNight.Name = "rdNight";
            this.rdNight.Size = new System.Drawing.Size(65, 22);
            this.rdNight.TabIndex = 3;
            this.rdNight.Tag = "15";
            this.rdNight.Text = "Night";
            this.rdNight.UseVisualStyleBackColor = true;
            this.rdNight.CheckedChanged += new System.EventHandler(this.rdNight_CheckedChanged);
            // 
            // rdMorning
            // 
            this.rdMorning.AutoSize = true;
            this.rdMorning.Checked = true;
            this.rdMorning.Location = new System.Drawing.Point(6, 24);
            this.rdMorning.Name = "rdMorning";
            this.rdMorning.Size = new System.Drawing.Size(87, 22);
            this.rdMorning.TabIndex = 2;
            this.rdMorning.TabStop = true;
            this.rdMorning.Tag = "5";
            this.rdMorning.Text = "Morning";
            this.rdMorning.UseVisualStyleBackColor = true;
            this.rdMorning.CheckedChanged += new System.EventHandler(this.rdMorning_CheckedChanged);
            // 
            // rdAfterNoon
            // 
            this.rdAfterNoon.AutoSize = true;
            this.rdAfterNoon.Location = new System.Drawing.Point(6, 52);
            this.rdAfterNoon.Name = "rdAfterNoon";
            this.rdAfterNoon.Size = new System.Drawing.Size(102, 22);
            this.rdAfterNoon.TabIndex = 1;
            this.rdAfterNoon.Tag = "10";
            this.rdAfterNoon.Text = "AfterNoon";
            this.rdAfterNoon.UseVisualStyleBackColor = true;
            this.rdAfterNoon.CheckedChanged += new System.EventHandler(this.rdAfterNoon_CheckedChanged);
            // 
            // gbChairType
            // 
            this.gbChairType.Controls.Add(this.rdVIP);
            this.gbChairType.Controls.Add(this.rdNormal);
            this.gbChairType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbChairType.Location = new System.Drawing.Point(252, 98);
            this.gbChairType.Name = "gbChairType";
            this.gbChairType.Size = new System.Drawing.Size(200, 72);
            this.gbChairType.TabIndex = 3;
            this.gbChairType.TabStop = false;
            this.gbChairType.Text = "Chair Type";
            // 
            // rdVIP
            // 
            this.rdVIP.AutoSize = true;
            this.rdVIP.ForeColor = System.Drawing.Color.Red;
            this.rdVIP.Location = new System.Drawing.Point(17, 37);
            this.rdVIP.Name = "rdVIP";
            this.rdVIP.Size = new System.Drawing.Size(51, 22);
            this.rdVIP.TabIndex = 2;
            this.rdVIP.Tag = "50";
            this.rdVIP.Text = "VIP";
            this.rdVIP.UseVisualStyleBackColor = true;
            this.rdVIP.CheckedChanged += new System.EventHandler(this.rdVIP_CheckedChanged);
            // 
            // rdNormal
            // 
            this.rdNormal.AutoSize = true;
            this.rdNormal.Checked = true;
            this.rdNormal.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.rdNormal.Location = new System.Drawing.Point(95, 37);
            this.rdNormal.Name = "rdNormal";
            this.rdNormal.Size = new System.Drawing.Size(81, 22);
            this.rdNormal.TabIndex = 1;
            this.rdNormal.TabStop = true;
            this.rdNormal.Tag = "20";
            this.rdNormal.Text = "Normal";
            this.rdNormal.UseVisualStyleBackColor = true;
            this.rdNormal.CheckedChanged += new System.EventHandler(this.rdNormal_CheckedChanged);
            // 
            // gbAdditions
            // 
            this.gbAdditions.Controls.Add(this.chbGlasses);
            this.gbAdditions.Controls.Add(this.chbIceDrink);
            this.gbAdditions.Controls.Add(this.chbPopCorn);
            this.gbAdditions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAdditions.Location = new System.Drawing.Point(252, 176);
            this.gbAdditions.Name = "gbAdditions";
            this.gbAdditions.Size = new System.Drawing.Size(200, 124);
            this.gbAdditions.TabIndex = 4;
            this.gbAdditions.TabStop = false;
            this.gbAdditions.Text = "Additions";
            // 
            // chbGlasses
            // 
            this.chbGlasses.AutoSize = true;
            this.chbGlasses.Location = new System.Drawing.Point(7, 84);
            this.chbGlasses.Name = "chbGlasses";
            this.chbGlasses.Size = new System.Drawing.Size(115, 22);
            this.chbGlasses.TabIndex = 2;
            this.chbGlasses.Tag = "16";
            this.chbGlasses.Text = "3D Glasses";
            this.chbGlasses.UseVisualStyleBackColor = true;
            this.chbGlasses.CheckedChanged += new System.EventHandler(this.chbGlasses_CheckedChanged);
            // 
            // chbIceDrink
            // 
            this.chbIceDrink.AutoSize = true;
            this.chbIceDrink.Location = new System.Drawing.Point(7, 56);
            this.chbIceDrink.Name = "chbIceDrink";
            this.chbIceDrink.Size = new System.Drawing.Size(94, 22);
            this.chbIceDrink.TabIndex = 1;
            this.chbIceDrink.Tag = "5";
            this.chbIceDrink.Text = "Ice Drink";
            this.chbIceDrink.UseVisualStyleBackColor = true;
            this.chbIceDrink.CheckedChanged += new System.EventHandler(this.chbIceDrink_CheckedChanged);
            // 
            // chbPopCorn
            // 
            this.chbPopCorn.AutoSize = true;
            this.chbPopCorn.Location = new System.Drawing.Point(7, 28);
            this.chbPopCorn.Name = "chbPopCorn";
            this.chbPopCorn.Size = new System.Drawing.Size(94, 22);
            this.chbPopCorn.TabIndex = 0;
            this.chbPopCorn.Tag = "12";
            this.chbPopCorn.Text = "PopCorn";
            this.chbPopCorn.UseVisualStyleBackColor = true;
            this.chbPopCorn.CheckedChanged += new System.EventHandler(this.chbPopCorn_CheckedChanged);
            // 
            // btnRevers
            // 
            this.btnRevers.ForeColor = System.Drawing.Color.Blue;
            this.btnRevers.Location = new System.Drawing.Point(594, 405);
            this.btnRevers.Name = "btnRevers";
            this.btnRevers.Size = new System.Drawing.Size(75, 23);
            this.btnRevers.TabIndex = 5;
            this.btnRevers.Text = "Revers";
            this.btnRevers.UseVisualStyleBackColor = true;
            this.btnRevers.Click += new System.EventHandler(this.btnRevers_Click);
            // 
            // btnReset
            // 
            this.btnReset.ForeColor = System.Drawing.Color.Red;
            this.btnReset.Location = new System.Drawing.Point(701, 405);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // gbOrderSummary
            // 
            this.gbOrderSummary.Controls.Add(this.lbPrice);
            this.gbOrderSummary.Controls.Add(this.label13);
            this.gbOrderSummary.Controls.Add(this.lbadditions);
            this.gbOrderSummary.Controls.Add(this.lbchairtype);
            this.gbOrderSummary.Controls.Add(this.lbshowtime);
            this.gbOrderSummary.Controls.Add(this.lbTypeMovie);
            this.gbOrderSummary.Controls.Add(this.label5);
            this.gbOrderSummary.Controls.Add(this.label4);
            this.gbOrderSummary.Controls.Add(this.label3);
            this.gbOrderSummary.Controls.Add(this.label2);
            this.gbOrderSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOrderSummary.Location = new System.Drawing.Point(588, 81);
            this.gbOrderSummary.Name = "gbOrderSummary";
            this.gbOrderSummary.Size = new System.Drawing.Size(200, 280);
            this.gbOrderSummary.TabIndex = 7;
            this.gbOrderSummary.TabStop = false;
            this.gbOrderSummary.Text = "Order Summary";
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Location = new System.Drawing.Point(144, 243);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(17, 18);
            this.lbPrice.TabIndex = 8;
            this.lbPrice.Text = "0";
            this.lbPrice.Click += new System.EventHandler(this.lbPrice_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(7, 243);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(132, 18);
            this.label13.TabIndex = 7;
            this.label13.Text = "Total Amount : $";
            // 
            // lbadditions
            // 
            this.lbadditions.AutoSize = true;
            this.lbadditions.Location = new System.Drawing.Point(110, 169);
            this.lbadditions.Name = "lbadditions";
            this.lbadditions.Size = new System.Drawing.Size(0, 18);
            this.lbadditions.TabIndex = 6;
            // 
            // lbchairtype
            // 
            this.lbchairtype.AutoSize = true;
            this.lbchairtype.Location = new System.Drawing.Point(119, 121);
            this.lbchairtype.Name = "lbchairtype";
            this.lbchairtype.Size = new System.Drawing.Size(0, 18);
            this.lbchairtype.TabIndex = 6;
            // 
            // lbshowtime
            // 
            this.lbshowtime.AutoSize = true;
            this.lbshowtime.Location = new System.Drawing.Point(119, 80);
            this.lbshowtime.Name = "lbshowtime";
            this.lbshowtime.Size = new System.Drawing.Size(0, 18);
            this.lbshowtime.TabIndex = 5;
            // 
            // lbTypeMovie
            // 
            this.lbTypeMovie.AutoSize = true;
            this.lbTypeMovie.Location = new System.Drawing.Point(110, 37);
            this.lbTypeMovie.Name = "lbTypeMovie";
            this.lbTypeMovie.Size = new System.Drawing.Size(0, 18);
            this.lbTypeMovie.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 18);
            this.label5.TabIndex = 3;
            this.label5.Text = "Additions :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "SchowTime :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "ChairType :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "Type Movie :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(256, 324);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(136, 15);
            this.label10.TabIndex = 8;
            this.label10.Text = "VIP  = %22 Discount";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(254, 363);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(198, 15);
            this.label11.TabIndex = 9;
            this.label11.Text = "Moning Show = 10% Discount";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(254, 405);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(177, 15);
            this.label12.TabIndex = 10;
            this.label12.Text = "Kids Movie= 35% Discount";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.gbOrderSummary);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnRevers);
            this.Controls.Add(this.gbAdditions);
            this.Controls.Add(this.gbChairType);
            this.Controls.Add(this.gbSchowTime);
            this.Controls.Add(this.gbTypeMove);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.gbTypeMove.ResumeLayout(false);
            this.gbTypeMove.PerformLayout();
            this.gbSchowTime.ResumeLayout(false);
            this.gbSchowTime.PerformLayout();
            this.gbChairType.ResumeLayout(false);
            this.gbChairType.PerformLayout();
            this.gbAdditions.ResumeLayout(false);
            this.gbAdditions.PerformLayout();
            this.gbOrderSummary.ResumeLayout(false);
            this.gbOrderSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbTypeMove;
        private System.Windows.Forms.RadioButton rdKids;
        private System.Windows.Forms.RadioButton rdDrama;
        private System.Windows.Forms.RadioButton rdAction;
        private System.Windows.Forms.GroupBox gbSchowTime;
        private System.Windows.Forms.RadioButton rdNight;
        private System.Windows.Forms.RadioButton rdMorning;
        private System.Windows.Forms.RadioButton rdAfterNoon;
        private System.Windows.Forms.GroupBox gbChairType;
        private System.Windows.Forms.RadioButton rdVIP;
        private System.Windows.Forms.RadioButton rdNormal;
        private System.Windows.Forms.GroupBox gbAdditions;
        private System.Windows.Forms.CheckBox chbGlasses;
        private System.Windows.Forms.CheckBox chbIceDrink;
        private System.Windows.Forms.CheckBox chbPopCorn;
        private System.Windows.Forms.Button btnRevers;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox gbOrderSummary;
        private System.Windows.Forms.Label lbadditions;
        private System.Windows.Forms.Label lbchairtype;
        private System.Windows.Forms.Label lbshowtime;
        private System.Windows.Forms.Label lbTypeMovie;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
    }
}

