namespace ProjectPizza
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
            this.GBSize = new System.Windows.Forms.GroupBox();
            this.rdGroS = new System.Windows.Forms.RadioButton();
            this.rdMitte = new System.Windows.Forms.RadioButton();
            this.rdkurz = new System.Windows.Forms.RadioButton();
            this.GBTeig = new System.Windows.Forms.GroupBox();
            this.rdFitt = new System.Windows.Forms.RadioButton();
            this.rdschlank = new System.Windows.Forms.RadioButton();
            this.GBToppings = new System.Windows.Forms.GroupBox();
            this.chbprppers = new System.Windows.Forms.CheckBox();
            this.chbtomato = new System.Windows.Forms.CheckBox();
            this.chbolivs = new System.Windows.Forms.CheckBox();
            this.chbmuchroom = new System.Windows.Forms.CheckBox();
            this.chbonin = new System.Windows.Forms.CheckBox();
            this.chbextra = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdHaus = new System.Windows.Forms.RadioButton();
            this.rdHier = new System.Windows.Forms.RadioButton();
            this.btnfrage = new System.Windows.Forms.Button();
            this.btnanfrodern = new System.Windows.Forms.Button();
            this.GBsummer = new System.Windows.Forms.GroupBox();
            this.labpraiczero = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.labtpen = new System.Windows.Forms.Label();
            this.labtyp = new System.Windows.Forms.Label();
            this.labsizeteig = new System.Windows.Forms.Label();
            this.labPrice = new System.Windows.Forms.Label();
            this.labTeig = new System.Windows.Forms.Label();
            this.labToppings = new System.Windows.Forms.Label();
            this.labSize = new System.Windows.Forms.Label();
            this.GBSize.SuspendLayout();
            this.GBTeig.SuspendLayout();
            this.GBToppings.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.GBsummer.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(191, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(407, 63);
            this.label1.TabIndex = 0;
            this.label1.Text = "Anfrage die Pizza";
            // 
            // GBSize
            // 
            this.GBSize.Controls.Add(this.rdGroS);
            this.GBSize.Controls.Add(this.rdMitte);
            this.GBSize.Controls.Add(this.rdkurz);
            this.GBSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBSize.Location = new System.Drawing.Point(23, 87);
            this.GBSize.Name = "GBSize";
            this.GBSize.Size = new System.Drawing.Size(200, 123);
            this.GBSize.TabIndex = 1;
            this.GBSize.TabStop = false;
            this.GBSize.Text = "Size";
            // 
            // rdGroS
            // 
            this.rdGroS.AutoSize = true;
            this.rdGroS.Location = new System.Drawing.Point(6, 86);
            this.rdGroS.Name = "rdGroS";
            this.rdGroS.Size = new System.Drawing.Size(60, 20);
            this.rdGroS.TabIndex = 2;
            this.rdGroS.Tag = "40";
            this.rdGroS.Text = "GroS";
            this.rdGroS.UseVisualStyleBackColor = true;
            this.rdGroS.CheckedChanged += new System.EventHandler(this.rdGroS_CheckedChanged);
            // 
            // rdMitte
            // 
            this.rdMitte.AutoSize = true;
            this.rdMitte.Location = new System.Drawing.Point(6, 60);
            this.rdMitte.Name = "rdMitte";
            this.rdMitte.Size = new System.Drawing.Size(58, 20);
            this.rdMitte.TabIndex = 1;
            this.rdMitte.Tag = "30";
            this.rdMitte.Text = "Mitte";
            this.rdMitte.UseVisualStyleBackColor = true;
            this.rdMitte.CheckedChanged += new System.EventHandler(this.rdMitte_CheckedChanged);
            // 
            // rdkurz
            // 
            this.rdkurz.AutoSize = true;
            this.rdkurz.Location = new System.Drawing.Point(6, 34);
            this.rdkurz.Name = "rdkurz";
            this.rdkurz.Size = new System.Drawing.Size(54, 20);
            this.rdkurz.TabIndex = 0;
            this.rdkurz.Tag = "20";
            this.rdkurz.Text = "Kurz";
            this.rdkurz.UseVisualStyleBackColor = true;
            this.rdkurz.CheckedChanged += new System.EventHandler(this.rdkurz_CheckedChanged);
            // 
            // GBTeig
            // 
            this.GBTeig.Controls.Add(this.rdFitt);
            this.GBTeig.Controls.Add(this.rdschlank);
            this.GBTeig.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBTeig.Location = new System.Drawing.Point(23, 243);
            this.GBTeig.Name = "GBTeig";
            this.GBTeig.Size = new System.Drawing.Size(200, 100);
            this.GBTeig.TabIndex = 2;
            this.GBTeig.TabStop = false;
            this.GBTeig.Text = "Teig Typ";
            // 
            // rdFitt
            // 
            this.rdFitt.AutoSize = true;
            this.rdFitt.Location = new System.Drawing.Point(7, 48);
            this.rdFitt.Name = "rdFitt";
            this.rdFitt.Size = new System.Drawing.Size(46, 20);
            this.rdFitt.TabIndex = 1;
            this.rdFitt.Tag = "10";
            this.rdFitt.Text = "Fitt";
            this.rdFitt.UseVisualStyleBackColor = true;
            this.rdFitt.CheckedChanged += new System.EventHandler(this.rdFitt_CheckedChanged);
            // 
            // rdschlank
            // 
            this.rdschlank.AutoSize = true;
            this.rdschlank.Location = new System.Drawing.Point(7, 22);
            this.rdschlank.Name = "rdschlank";
            this.rdschlank.Size = new System.Drawing.Size(84, 20);
            this.rdschlank.TabIndex = 0;
            this.rdschlank.Tag = "0";
            this.rdschlank.Text = "Schlank ";
            this.rdschlank.UseVisualStyleBackColor = true;
            this.rdschlank.CheckedChanged += new System.EventHandler(this.rdschlank_CheckedChanged);
            // 
            // GBToppings
            // 
            this.GBToppings.Controls.Add(this.chbprppers);
            this.GBToppings.Controls.Add(this.chbtomato);
            this.GBToppings.Controls.Add(this.chbolivs);
            this.GBToppings.Controls.Add(this.chbmuchroom);
            this.GBToppings.Controls.Add(this.chbonin);
            this.GBToppings.Controls.Add(this.chbextra);
            this.GBToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBToppings.Location = new System.Drawing.Point(296, 87);
            this.GBToppings.Name = "GBToppings";
            this.GBToppings.Size = new System.Drawing.Size(252, 123);
            this.GBToppings.TabIndex = 3;
            this.GBToppings.TabStop = false;
            this.GBToppings.Text = "Toppings";
            // 
            // chbprppers
            // 
            this.chbprppers.AutoSize = true;
            this.chbprppers.Location = new System.Drawing.Point(126, 77);
            this.chbprppers.Name = "chbprppers";
            this.chbprppers.Size = new System.Drawing.Size(131, 20);
            this.chbprppers.TabIndex = 5;
            this.chbprppers.Tag = "2";
            this.chbprppers.Text = "Green Peppers";
            this.chbprppers.UseVisualStyleBackColor = true;
            this.chbprppers.CheckedChanged += new System.EventHandler(this.chbprppers_CheckedChanged);
            // 
            // chbtomato
            // 
            this.chbtomato.AutoSize = true;
            this.chbtomato.Location = new System.Drawing.Point(7, 77);
            this.chbtomato.Name = "chbtomato";
            this.chbtomato.Size = new System.Drawing.Size(96, 20);
            this.chbtomato.TabIndex = 4;
            this.chbtomato.Tag = "3";
            this.chbtomato.Text = "Tomatoes";
            this.chbtomato.UseVisualStyleBackColor = true;
            this.chbtomato.CheckedChanged += new System.EventHandler(this.chbtomato_CheckedChanged);
            // 
            // chbolivs
            // 
            this.chbolivs.AutoSize = true;
            this.chbolivs.Location = new System.Drawing.Point(126, 51);
            this.chbolivs.Name = "chbolivs";
            this.chbolivs.Size = new System.Drawing.Size(59, 20);
            this.chbolivs.TabIndex = 3;
            this.chbolivs.Tag = "5";
            this.chbolivs.Text = "olivs";
            this.chbolivs.UseVisualStyleBackColor = true;
            this.chbolivs.CheckedChanged += new System.EventHandler(this.chbolivs_CheckedChanged);
            // 
            // chbmuchroom
            // 
            this.chbmuchroom.AutoSize = true;
            this.chbmuchroom.Location = new System.Drawing.Point(7, 51);
            this.chbmuchroom.Name = "chbmuchroom";
            this.chbmuchroom.Size = new System.Drawing.Size(113, 20);
            this.chbmuchroom.TabIndex = 2;
            this.chbmuchroom.Tag = "2";
            this.chbmuchroom.Text = "Muschrooms";
            this.chbmuchroom.UseVisualStyleBackColor = true;
            this.chbmuchroom.CheckedChanged += new System.EventHandler(this.chbmuchroom_CheckedChanged);
            // 
            // chbonin
            // 
            this.chbonin.AutoSize = true;
            this.chbonin.Location = new System.Drawing.Point(126, 22);
            this.chbonin.Name = "chbonin";
            this.chbonin.Size = new System.Drawing.Size(55, 20);
            this.chbonin.TabIndex = 1;
            this.chbonin.Tag = "5";
            this.chbonin.Text = "onin";
            this.chbonin.UseVisualStyleBackColor = true;
            this.chbonin.CheckedChanged += new System.EventHandler(this.chbonin_CheckedChanged);
            // 
            // chbextra
            // 
            this.chbextra.AutoSize = true;
            this.chbextra.Location = new System.Drawing.Point(7, 22);
            this.chbextra.Name = "chbextra";
            this.chbextra.Size = new System.Drawing.Size(116, 20);
            this.chbextra.TabIndex = 0;
            this.chbextra.Tag = "5";
            this.chbextra.Text = "Extra Schess";
            this.chbextra.UseVisualStyleBackColor = true;
            this.chbextra.CheckedChanged += new System.EventHandler(this.chbextra_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdHaus);
            this.groupBox1.Controls.Add(this.rdHier);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(329, 291);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 91);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Wo Mochtest Du Essen?";
            // 
            // rdHaus
            // 
            this.rdHaus.AutoSize = true;
            this.rdHaus.Location = new System.Drawing.Point(7, 48);
            this.rdHaus.Name = "rdHaus";
            this.rdHaus.Size = new System.Drawing.Size(81, 20);
            this.rdHaus.TabIndex = 1;
            this.rdHaus.Text = "im Haus";
            this.rdHaus.UseVisualStyleBackColor = true;
            // 
            // rdHier
            // 
            this.rdHier.AutoSize = true;
            this.rdHier.Location = new System.Drawing.Point(7, 22);
            this.rdHier.Name = "rdHier";
            this.rdHier.Size = new System.Drawing.Size(54, 20);
            this.rdHier.TabIndex = 0;
            this.rdHier.Text = "Hier";
            this.rdHier.UseVisualStyleBackColor = true;
            // 
            // btnfrage
            // 
            this.btnfrage.Location = new System.Drawing.Point(255, 425);
            this.btnfrage.Name = "btnfrage";
            this.btnfrage.Size = new System.Drawing.Size(101, 45);
            this.btnfrage.TabIndex = 5;
            this.btnfrage.Text = "Anfrage Pizza";
            this.btnfrage.UseVisualStyleBackColor = true;
            this.btnfrage.Click += new System.EventHandler(this.btnfrage_Click);
            // 
            // btnanfrodern
            // 
            this.btnanfrodern.Location = new System.Drawing.Point(430, 425);
            this.btnanfrodern.Name = "btnanfrodern";
            this.btnanfrodern.Size = new System.Drawing.Size(118, 39);
            this.btnanfrodern.TabIndex = 6;
            this.btnanfrodern.Text = "Anfordern";
            this.btnanfrodern.UseVisualStyleBackColor = true;
            this.btnanfrodern.Click += new System.EventHandler(this.btnanfrodern_Click);
            // 
            // GBsummer
            // 
            this.GBsummer.Controls.Add(this.labpraiczero);
            this.GBsummer.Controls.Add(this.label5);
            this.GBsummer.Controls.Add(this.labtpen);
            this.GBsummer.Controls.Add(this.labtyp);
            this.GBsummer.Controls.Add(this.labsizeteig);
            this.GBsummer.Controls.Add(this.labPrice);
            this.GBsummer.Controls.Add(this.labTeig);
            this.GBsummer.Controls.Add(this.labToppings);
            this.GBsummer.Controls.Add(this.labSize);
            this.GBsummer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBsummer.Location = new System.Drawing.Point(572, 87);
            this.GBsummer.Name = "GBsummer";
            this.GBsummer.Size = new System.Drawing.Size(272, 275);
            this.GBsummer.TabIndex = 7;
            this.GBsummer.TabStop = false;
            this.GBsummer.Text = "Summer ";
            // 
            // labpraiczero
            // 
            this.labpraiczero.AutoSize = true;
            this.labpraiczero.Location = new System.Drawing.Point(40, 231);
            this.labpraiczero.Name = "labpraiczero";
            this.labpraiczero.Size = new System.Drawing.Size(23, 16);
            this.labpraiczero.TabIndex = 9;
            this.labpraiczero.Text = "$0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 231);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 8;
            // 
            // labtpen
            // 
            this.labtpen.AutoSize = true;
            this.labtpen.Location = new System.Drawing.Point(13, 93);
            this.labtpen.Name = "labtpen";
            this.labtpen.Size = new System.Drawing.Size(94, 16);
            this.labtpen.TabIndex = 7;
            this.labtpen.Text = "no Toppings";
            // 
            // labtyp
            // 
            this.labtyp.AutoSize = true;
            this.labtyp.Location = new System.Drawing.Point(90, 159);
            this.labtyp.Name = "labtyp";
            this.labtyp.Size = new System.Drawing.Size(50, 16);
            this.labtyp.TabIndex = 6;
            this.labtyp.Text = "label3";
            // 
            // labsizeteig
            // 
            this.labsizeteig.AutoSize = true;
            this.labsizeteig.Location = new System.Drawing.Point(59, 31);
            this.labsizeteig.Name = "labsizeteig";
            this.labsizeteig.Size = new System.Drawing.Size(50, 16);
            this.labsizeteig.TabIndex = 5;
            this.labsizeteig.Text = "label2";
            // 
            // labPrice
            // 
            this.labPrice.AutoSize = true;
            this.labPrice.Location = new System.Drawing.Point(6, 207);
            this.labPrice.Name = "labPrice";
            this.labPrice.Size = new System.Drawing.Size(100, 16);
            this.labPrice.TabIndex = 4;
            this.labPrice.Text = "Tototal Price:";
            // 
            // labTeig
            // 
            this.labTeig.AutoSize = true;
            this.labTeig.Location = new System.Drawing.Point(6, 159);
            this.labTeig.Name = "labTeig";
            this.labTeig.Size = new System.Drawing.Size(78, 16);
            this.labTeig.TabIndex = 3;
            this.labTeig.Text = "Teig Typ :";
            // 
            // labToppings
            // 
            this.labToppings.AutoSize = true;
            this.labToppings.Location = new System.Drawing.Point(6, 67);
            this.labToppings.Name = "labToppings";
            this.labToppings.Size = new System.Drawing.Size(81, 16);
            this.labToppings.TabIndex = 1;
            this.labToppings.Text = "Toppings :";
            // 
            // labSize
            // 
            this.labSize.AutoSize = true;
            this.labSize.Location = new System.Drawing.Point(7, 31);
            this.labSize.Name = "labSize";
            this.labSize.Size = new System.Drawing.Size(45, 16);
            this.labSize.TabIndex = 0;
            this.labSize.Text = "Size :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 515);
            this.Controls.Add(this.GBsummer);
            this.Controls.Add(this.btnanfrodern);
            this.Controls.Add(this.btnfrage);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.GBToppings);
            this.Controls.Add(this.GBTeig);
            this.Controls.Add(this.GBSize);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.GBSize.ResumeLayout(false);
            this.GBSize.PerformLayout();
            this.GBTeig.ResumeLayout(false);
            this.GBTeig.PerformLayout();
            this.GBToppings.ResumeLayout(false);
            this.GBToppings.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GBsummer.ResumeLayout(false);
            this.GBsummer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GBSize;
        private System.Windows.Forms.RadioButton rdGroS;
        private System.Windows.Forms.RadioButton rdMitte;
        private System.Windows.Forms.RadioButton rdkurz;
        private System.Windows.Forms.GroupBox GBTeig;
        private System.Windows.Forms.RadioButton rdFitt;
        private System.Windows.Forms.RadioButton rdschlank;
        private System.Windows.Forms.GroupBox GBToppings;
        private System.Windows.Forms.CheckBox chbprppers;
        private System.Windows.Forms.CheckBox chbtomato;
        private System.Windows.Forms.CheckBox chbolivs;
        private System.Windows.Forms.CheckBox chbmuchroom;
        private System.Windows.Forms.CheckBox chbonin;
        private System.Windows.Forms.CheckBox chbextra;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdHaus;
        private System.Windows.Forms.RadioButton rdHier;
        private System.Windows.Forms.Button btnfrage;
        private System.Windows.Forms.Button btnanfrodern;
        private System.Windows.Forms.GroupBox GBsummer;
        private System.Windows.Forms.Label labPrice;
        private System.Windows.Forms.Label labTeig;
        private System.Windows.Forms.Label labToppings;
        private System.Windows.Forms.Label labSize;
        private System.Windows.Forms.Label labpraiczero;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labtpen;
        private System.Windows.Forms.Label labtyp;
        private System.Windows.Forms.Label labsizeteig;
    }
}

