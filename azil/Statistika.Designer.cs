namespace azil
{
    partial class Statistika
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
            this.lstStats = new System.Windows.Forms.ListBox();
            this.btnUcitaj = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstStats
            // 
            this.lstStats.FormattingEnabled = true;
            this.lstStats.Location = new System.Drawing.Point(12, 22);
            this.lstStats.Name = "lstStats";
            this.lstStats.Size = new System.Drawing.Size(232, 108);
            this.lstStats.TabIndex = 0;
            this.lstStats.SelectedIndexChanged += new System.EventHandler(this.lstStats_SelectedIndexChanged);
            // 
            // btnUcitaj
            // 
            this.btnUcitaj.Location = new System.Drawing.Point(75, 148);
            this.btnUcitaj.Name = "btnUcitaj";
            this.btnUcitaj.Size = new System.Drawing.Size(113, 34);
            this.btnUcitaj.TabIndex = 1;
            this.btnUcitaj.Text = "Ucitaj";
            this.btnUcitaj.UseVisualStyleBackColor = true;
            // 
            // Statistika
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnUcitaj);
            this.Controls.Add(this.lstStats);
            this.Name = "Statistika";
            this.Text = "Statistika";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstStats;
        private System.Windows.Forms.Button btnUcitaj;
    }
}