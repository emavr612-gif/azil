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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Statistika));
            this.lstStats = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lstStats
            // 
            this.lstStats.FormattingEnabled = true;
            this.lstStats.ItemHeight = 20;
            this.lstStats.Location = new System.Drawing.Point(39, 35);
            this.lstStats.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lstStats.Name = "lstStats";
            this.lstStats.Size = new System.Drawing.Size(346, 164);
            this.lstStats.TabIndex = 0;
            this.lstStats.SelectedIndexChanged += new System.EventHandler(this.lstStats_SelectedIndexChanged);
            // 
            // Statistika
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(433, 240);
            this.Controls.Add(this.lstStats);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Statistika";
            this.Text = "Statistika";
            this.Load += new System.EventHandler(this.Statistika_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstStats;
    }
}