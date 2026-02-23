namespace azil
{
    partial class Unos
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
            this.txtIme = new System.Windows.Forms.TextBox();
            this.txtVrsta = new System.Windows.Forms.TextBox();
            this.txtPasmina = new System.Windows.Forms.TextBox();
            this.rbM = new System.Windows.Forms.RadioButton();
            this.rbZ = new System.Windows.Forms.RadioButton();
            this.nud1 = new System.Windows.Forms.NumericUpDown();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.cbCijep = new System.Windows.Forms.CheckBox();
            this.cbKast = new System.Windows.Forms.CheckBox();
            this.txtNapomena = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.pb = new System.Windows.Forms.PictureBox();
            this.btnSpremi = new System.Windows.Forms.Button();
            this.btnUcitaj = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).BeginInit();
            this.SuspendLayout();
            // 
            // txtIme
            // 
            this.txtIme.Location = new System.Drawing.Point(28, 31);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(131, 20);
            this.txtIme.TabIndex = 0;
            this.txtIme.Text = "Ime";
            this.txtIme.TextChanged += new System.EventHandler(this.txtIme_TextChanged);
            // 
            // txtVrsta
            // 
            this.txtVrsta.Location = new System.Drawing.Point(28, 67);
            this.txtVrsta.Name = "txtVrsta";
            this.txtVrsta.Size = new System.Drawing.Size(131, 20);
            this.txtVrsta.TabIndex = 1;
            this.txtVrsta.Text = "Vrsta";
            this.txtVrsta.TextChanged += new System.EventHandler(this.txtVrsta_TextChanged);
            // 
            // txtPasmina
            // 
            this.txtPasmina.Location = new System.Drawing.Point(28, 103);
            this.txtPasmina.Name = "txtPasmina";
            this.txtPasmina.Size = new System.Drawing.Size(131, 20);
            this.txtPasmina.TabIndex = 2;
            this.txtPasmina.Text = "Pasmina";
            this.txtPasmina.TextChanged += new System.EventHandler(this.txtPasmina_TextChanged);
            // 
            // rbM
            // 
            this.rbM.AutoSize = true;
            this.rbM.Location = new System.Drawing.Point(28, 145);
            this.rbM.Name = "rbM";
            this.rbM.Size = new System.Drawing.Size(34, 17);
            this.rbM.TabIndex = 3;
            this.rbM.TabStop = true;
            this.rbM.Text = "M";
            this.rbM.UseVisualStyleBackColor = true;
            this.rbM.CheckedChanged += new System.EventHandler(this.rbM_CheckedChanged);
            // 
            // rbZ
            // 
            this.rbZ.AutoSize = true;
            this.rbZ.Location = new System.Drawing.Point(68, 145);
            this.rbZ.Name = "rbZ";
            this.rbZ.Size = new System.Drawing.Size(32, 17);
            this.rbZ.TabIndex = 4;
            this.rbZ.TabStop = true;
            this.rbZ.Text = "Ž";
            this.rbZ.UseVisualStyleBackColor = true;
            this.rbZ.CheckedChanged += new System.EventHandler(this.rbZ_CheckedChanged);
            // 
            // nud1
            // 
            this.nud1.Location = new System.Drawing.Point(106, 145);
            this.nud1.Name = "nud1";
            this.nud1.Size = new System.Drawing.Size(53, 20);
            this.nud1.TabIndex = 5;
            this.nud1.ValueChanged += new System.EventHandler(this.nud1_ValueChanged);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(28, 180);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(131, 20);
            this.dateTimePicker1.TabIndex = 6;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // cbCijep
            // 
            this.cbCijep.AutoSize = true;
            this.cbCijep.Location = new System.Drawing.Point(28, 215);
            this.cbCijep.Name = "cbCijep";
            this.cbCijep.Size = new System.Drawing.Size(65, 17);
            this.cbCijep.TabIndex = 7;
            this.cbCijep.Text = "Cijepljen";
            this.cbCijep.UseVisualStyleBackColor = true;
            this.cbCijep.CheckedChanged += new System.EventHandler(this.cbCijep_CheckedChanged);
            // 
            // cbKast
            // 
            this.cbKast.AutoSize = true;
            this.cbKast.Location = new System.Drawing.Point(99, 215);
            this.cbKast.Name = "cbKast";
            this.cbKast.Size = new System.Drawing.Size(67, 17);
            this.cbKast.TabIndex = 8;
            this.cbKast.Text = "Kastriran";
            this.cbKast.UseVisualStyleBackColor = true;
            this.cbKast.CheckedChanged += new System.EventHandler(this.cbKast_CheckedChanged);
            // 
            // txtNapomena
            // 
            this.txtNapomena.Location = new System.Drawing.Point(28, 250);
            this.txtNapomena.Name = "txtNapomena";
            this.txtNapomena.Size = new System.Drawing.Size(131, 20);
            this.txtNapomena.TabIndex = 9;
            this.txtNapomena.Text = "Napomena";
            this.txtNapomena.TextChanged += new System.EventHandler(this.txtNapomena_TextChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // pb
            // 
            this.pb.Location = new System.Drawing.Point(188, 37);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(138, 140);
            this.pb.TabIndex = 10;
            this.pb.TabStop = false;
            this.pb.Click += new System.EventHandler(this.pb_Click);
            // 
            // btnSpremi
            // 
            this.btnSpremi.Location = new System.Drawing.Point(207, 243);
            this.btnSpremi.Name = "btnSpremi";
            this.btnSpremi.Size = new System.Drawing.Size(87, 32);
            this.btnSpremi.TabIndex = 11;
            this.btnSpremi.Text = "Spremi";
            this.btnSpremi.UseVisualStyleBackColor = true;
            this.btnSpremi.Click += new System.EventHandler(this.btnSpremi_Click);
            // 
            // btnUcitaj
            // 
            this.btnUcitaj.Location = new System.Drawing.Point(197, 183);
            this.btnUcitaj.Name = "btnUcitaj";
            this.btnUcitaj.Size = new System.Drawing.Size(112, 23);
            this.btnUcitaj.TabIndex = 12;
            this.btnUcitaj.Text = "Ucitaj sliku";
            this.btnUcitaj.UseVisualStyleBackColor = true;
            this.btnUcitaj.Click += new System.EventHandler(this.btnUcitaj_Click);
            // 
            // Unos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 312);
            this.Controls.Add(this.btnUcitaj);
            this.Controls.Add(this.btnSpremi);
            this.Controls.Add(this.pb);
            this.Controls.Add(this.txtNapomena);
            this.Controls.Add(this.cbKast);
            this.Controls.Add(this.cbCijep);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.nud1);
            this.Controls.Add(this.rbZ);
            this.Controls.Add(this.rbM);
            this.Controls.Add(this.txtPasmina);
            this.Controls.Add(this.txtVrsta);
            this.Controls.Add(this.txtIme);
            this.Name = "Unos";
            this.Text = "Unos";
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.TextBox txtVrsta;
        private System.Windows.Forms.TextBox txtPasmina;
        private System.Windows.Forms.RadioButton rbM;
        private System.Windows.Forms.RadioButton rbZ;
        private System.Windows.Forms.NumericUpDown nud1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.CheckBox cbCijep;
        private System.Windows.Forms.CheckBox cbKast;
        private System.Windows.Forms.TextBox txtNapomena;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.PictureBox pb;
        private System.Windows.Forms.Button btnSpremi;
        private System.Windows.Forms.Button btnUcitaj;
    }
}