namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class SlotDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SlotDetail));
            this.lblMessage = new System.Windows.Forms.Label();
            this.pctArrow1 = new System.Windows.Forms.PictureBox();
            this.txtSlot = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessage.Name = "lblMessage";
            // 
            // pctArrow1
            // 
            resources.ApplyResources(this.pctArrow1, "pctArrow1");
            this.pctArrow1.Name = "pctArrow1";
            // 
            // txtSlot
            // 
            resources.ApplyResources(this.txtSlot, "txtSlot");
            this.txtSlot.Name = "txtSlot";
            // 
            // SlotDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.txtSlot);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.pctArrow1);
            this.Name = "SlotDetail";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.PictureBox pctArrow1;
        private System.Windows.Forms.Label txtSlot;
    }
}
