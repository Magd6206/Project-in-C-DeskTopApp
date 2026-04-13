namespace MyFirstWinFormProject
{
    partial class Form2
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
            this.btnChwoPartOne = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnChwoPartOne
            // 
            this.btnChwoPartOne.Location = new System.Drawing.Point(207, 48);
            this.btnChwoPartOne.Name = "btnChwoPartOne";
            this.btnChwoPartOne.Size = new System.Drawing.Size(233, 62);
            this.btnChwoPartOne.TabIndex = 0;
            this.btnChwoPartOne.Text = "chow F1";
            this.btnChwoPartOne.UseVisualStyleBackColor = true;
            this.btnChwoPartOne.Click += new System.EventHandler(this.btnChwoPartOne_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(226, 148);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(233, 62);
            this.button1.TabIndex = 1;
            this.button1.Text = "chow F1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(685, 359);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnChwoPartOne);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnChwoPartOne;
        private System.Windows.Forms.Button button1;
    }
}