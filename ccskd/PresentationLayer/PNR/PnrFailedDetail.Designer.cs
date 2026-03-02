namespace tmsitalia.ccskd.PresentationLayer.PNR
{
    partial class PnrFailedDetail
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PnrFailedDetail));
            this.pctArrow1 = new System.Windows.Forms.PictureBox();
            this.pctArrow2 = new System.Windows.Forms.PictureBox();
            this.lblError = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pctArrow1
            // 
            resources.ApplyResources(this.pctArrow1, "pctArrow1");
            this.pctArrow1.Name = "pctArrow1";
            // 
            // pctArrow2
            // 
            resources.ApplyResources(this.pctArrow2, "pctArrow2");
            this.pctArrow2.Name = "pctArrow2";
            // 
            // lblError
            // 
            resources.ApplyResources(this.lblError, "lblError");
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Name = "lblError";
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessage.Name = "lblMessage";
            // 
            // PnrFailedDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.pctArrow2);
            this.Controls.Add(this.pctArrow1);
            this.Name = "PnrFailedDetail";
            this.Click += new System.EventHandler(this.PnrFailedDetail_Click);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pctArrow1;
        private System.Windows.Forms.PictureBox pctArrow2;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblMessage;
    }
}
