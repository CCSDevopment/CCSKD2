namespace tmsitalia.ccskd.PresentationLayer.PNR
{
    partial class PnrPasswordDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PnrPasswordDetail));
            this.lblMessage = new System.Windows.Forms.Label();
            this.pctArrow = new System.Windows.Forms.PictureBox();
            this.txtPNR = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessage.Name = "lblMessage";
            // 
            // pctArrow
            // 
            resources.ApplyResources(this.pctArrow, "pctArrow");
            this.pctArrow.Name = "pctArrow";
            // 
            // txtPNR
            // 
            resources.ApplyResources(this.txtPNR, "txtPNR");
            this.txtPNR.Name = "txtPNR";
            // 
            // PnrPasswordDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.txtPNR);
            this.Controls.Add(this.pctArrow);
            this.Controls.Add(this.lblMessage);
            this.Name = "PnrPasswordDetail";
            resources.ApplyResources(this, "$this");
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.PictureBox pctArrow;
        private System.Windows.Forms.Label txtPNR;
    }
}
