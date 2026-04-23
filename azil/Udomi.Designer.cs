namespace azil
{
    partial class Udomi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Udomi));
            this.lstZivotinje = new System.Windows.Forms.ListBox();
            this.dtpUdomi = new System.Windows.Forms.DateTimePicker();
            this.txtUdomitelj = new System.Windows.Forms.TextBox();
            this.mtbBroj = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pbSlika = new System.Windows.Forms.PictureBox();
            this.btnUdomi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbSlika)).BeginInit();
            this.SuspendLayout();
            // 
            // lstZivotinje
            // 
            this.lstZivotinje.FormattingEnabled = true;
            this.lstZivotinje.ItemHeight = 20;
            this.lstZivotinje.Location = new System.Drawing.Point(12, 12);
            this.lstZivotinje.Name = "lstZivotinje";
            this.lstZivotinje.Size = new System.Drawing.Size(530, 164);
            this.lstZivotinje.TabIndex = 0;
            this.lstZivotinje.SelectedIndexChanged += new System.EventHandler(this.lstZivotinje_SelectedIndexChanged);
            // 
            // dtpUdomi
            // 
            this.dtpUdomi.Location = new System.Drawing.Point(21, 200);
            this.dtpUdomi.Name = "dtpUdomi";
            this.dtpUdomi.Size = new System.Drawing.Size(272, 26);
            this.dtpUdomi.TabIndex = 1;
            this.dtpUdomi.ValueChanged += new System.EventHandler(this.dtpUdomi_ValueChanged);
            // 
            // txtUdomitelj
            // 
            this.txtUdomitelj.Location = new System.Drawing.Point(21, 237);
            this.txtUdomitelj.Name = "txtUdomitelj";
            this.txtUdomitelj.Size = new System.Drawing.Size(272, 26);
            this.txtUdomitelj.TabIndex = 2;
            this.txtUdomitelj.Text = "Ime udomitelja";
            this.txtUdomitelj.TextChanged += new System.EventHandler(this.txtUdomitelj_TextChanged);
            // 
            // mtbBroj
            // 
            this.mtbBroj.Location = new System.Drawing.Point(121, 277);
            this.mtbBroj.Mask = "(999) 000-0000";
            this.mtbBroj.Name = "mtbBroj";
            this.mtbBroj.Size = new System.Drawing.Size(145, 26);
            this.mtbBroj.TabIndex = 3;
            this.mtbBroj.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbBroj_MaskInputRejected);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 280);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Kontakt broj:";
            // 
            // pbSlika
            // 
            this.pbSlika.Location = new System.Drawing.Point(313, 193);
            this.pbSlika.Name = "pbSlika";
            this.pbSlika.Size = new System.Drawing.Size(229, 226);
            this.pbSlika.TabIndex = 5;
            this.pbSlika.TabStop = false;
            this.pbSlika.Click += new System.EventHandler(this.pbSlika_Click);
            // 
            // btnUdomi
            // 
            this.btnUdomi.Location = new System.Drawing.Point(100, 328);
            this.btnUdomi.Name = "btnUdomi";
            this.btnUdomi.Size = new System.Drawing.Size(88, 41);
            this.btnUdomi.TabIndex = 6;
            this.btnUdomi.Text = "Udomi";
            this.btnUdomi.UseVisualStyleBackColor = true;
            this.btnUdomi.Click += new System.EventHandler(this.btnUdomi_Click);
            // 
            // Udomi
            // 
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(567, 431);
            this.Controls.Add(this.btnUdomi);
            this.Controls.Add(this.pbSlika);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.mtbBroj);
            this.Controls.Add(this.txtUdomitelj);
            this.Controls.Add(this.dtpUdomi);
            this.Controls.Add(this.lstZivotinje);
            this.Name = "Udomi";
            this.Load += new System.EventHandler(this.frmUdomi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbSlika)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstZivotinje;
        private System.Windows.Forms.DateTimePicker dtpUdomi;
        private System.Windows.Forms.TextBox txtUdomitelj;
        private System.Windows.Forms.MaskedTextBox mtbBroj;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbSlika;
        private System.Windows.Forms.Button btnUdomi;
    }
}