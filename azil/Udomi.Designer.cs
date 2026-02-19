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
            this.lstPrikaz = new System.Windows.Forms.ListBox();
            this.dtpUdom = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // lstPrikaz
            // 
            this.lstPrikaz.FormattingEnabled = true;
            this.lstPrikaz.Location = new System.Drawing.Point(12, 27);
            this.lstPrikaz.Name = "lstPrikaz";
            this.lstPrikaz.Size = new System.Drawing.Size(227, 82);
            this.lstPrikaz.TabIndex = 0;
            // 
            // dtpUdom
            // 
            this.dtpUdom.Location = new System.Drawing.Point(268, 27);
            this.dtpUdom.Name = "dtpUdom";
            this.dtpUdom.Size = new System.Drawing.Size(200, 20);
            this.dtpUdom.TabIndex = 1;
            // 
            // Udomi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dtpUdom);
            this.Controls.Add(this.lstPrikaz);
            this.Name = "Udomi";
            this.Text = "Udomi";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstPrikaz;
        private System.Windows.Forms.DateTimePicker dtpUdom;
    }
}