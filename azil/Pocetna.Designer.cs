namespace azil
{
    partial class Pocetna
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pocetna));
            this.btnUnos = new System.Windows.Forms.Button();
            this.btnPregled = new System.Windows.Forms.Button();
            this.btnFilt = new System.Windows.Forms.Button();
            this.btnUdom = new System.Windows.Forms.Button();
            this.btnStat = new System.Windows.Forms.Button();
            this.btnIzlaz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUnos
            // 
            this.btnUnos.Location = new System.Drawing.Point(52, 54);
            this.btnUnos.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUnos.Name = "btnUnos";
            this.btnUnos.Size = new System.Drawing.Size(196, 46);
            this.btnUnos.TabIndex = 0;
            this.btnUnos.Text = "Unos";
            this.btnUnos.UseVisualStyleBackColor = true;
            this.btnUnos.Click += new System.EventHandler(this.btnUnos_Click);
            // 
            // btnPregled
            // 
            this.btnPregled.Location = new System.Drawing.Point(52, 122);
            this.btnPregled.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPregled.Name = "btnPregled";
            this.btnPregled.Size = new System.Drawing.Size(196, 49);
            this.btnPregled.TabIndex = 1;
            this.btnPregled.Text = "Pregled";
            this.btnPregled.UseVisualStyleBackColor = true;
            this.btnPregled.Click += new System.EventHandler(this.btnPregled_Click);
            // 
            // btnFilt
            // 
            this.btnFilt.Location = new System.Drawing.Point(52, 195);
            this.btnFilt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnFilt.Name = "btnFilt";
            this.btnFilt.Size = new System.Drawing.Size(196, 49);
            this.btnFilt.TabIndex = 2;
            this.btnFilt.Text = "Filtriranje";
            this.btnFilt.UseVisualStyleBackColor = true;
            this.btnFilt.Click += new System.EventHandler(this.btnFilt_Click);
            // 
            // btnUdom
            // 
            this.btnUdom.Location = new System.Drawing.Point(52, 268);
            this.btnUdom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUdom.Name = "btnUdom";
            this.btnUdom.Size = new System.Drawing.Size(196, 52);
            this.btnUdom.TabIndex = 3;
            this.btnUdom.Text = "Udomljavanje";
            this.btnUdom.UseVisualStyleBackColor = true;
            this.btnUdom.Click += new System.EventHandler(this.btnUdom_Click);
            // 
            // btnStat
            // 
            this.btnStat.Location = new System.Drawing.Point(52, 343);
            this.btnStat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStat.Name = "btnStat";
            this.btnStat.Size = new System.Drawing.Size(196, 46);
            this.btnStat.TabIndex = 4;
            this.btnStat.Text = "Statistika";
            this.btnStat.UseVisualStyleBackColor = true;
            this.btnStat.Click += new System.EventHandler(this.btnStat_Click);
            // 
            // btnIzlaz
            // 
            this.btnIzlaz.Location = new System.Drawing.Point(86, 417);
            this.btnIzlaz.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnIzlaz.Name = "btnIzlaz";
            this.btnIzlaz.Size = new System.Drawing.Size(112, 35);
            this.btnIzlaz.TabIndex = 5;
            this.btnIzlaz.Text = "Izlaz";
            this.btnIzlaz.UseVisualStyleBackColor = true;
            this.btnIzlaz.Click += new System.EventHandler(this.btnIzlaz_Click);
            // 
            // Pocetna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(308, 507);
            this.Controls.Add(this.btnIzlaz);
            this.Controls.Add(this.btnStat);
            this.Controls.Add(this.btnUdom);
            this.Controls.Add(this.btnFilt);
            this.Controls.Add(this.btnPregled);
            this.Controls.Add(this.btnUnos);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Pocetna";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUnos;
        private System.Windows.Forms.Button btnPregled;
        private System.Windows.Forms.Button btnFilt;
        private System.Windows.Forms.Button btnUdom;
        private System.Windows.Forms.Button btnStat;
        private System.Windows.Forms.Button btnIzlaz;
    }
}

