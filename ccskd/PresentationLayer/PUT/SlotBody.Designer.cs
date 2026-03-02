namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class SlotBody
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
            this.keyb = new tmsitalia.ccskd.PresentationLayer.Keyboard();
            this.slotDetail = new tmsitalia.ccskd.PresentationLayer.PUT.SlotDetail();
            this.SuspendLayout();
            // 
            // keyboard1
            // 
            this.keyb.Location = new System.Drawing.Point(513, 22);
            this.keyb.Name = "keyboard1";
            this.keyb.Size = new System.Drawing.Size(255, 300);
            this.keyb.TabIndex = 0;
            // 
            // sC14Text1
            // 
            this.slotDetail.Location = new System.Drawing.Point(0, 0);
            this.slotDetail.Name = "sC14Text1";
            this.slotDetail.Size = new System.Drawing.Size(400, 348);
            this.slotDetail.TabIndex = 1;
            // 
            // SC14Body
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.slotDetail);
            this.Controls.Add(this.keyb);
            this.Name = "SC14Body";
            this.Size = new System.Drawing.Size(800, 348);
            this.ResumeLayout(false);

        }

        #endregion

        private Keyboard keyb;
        private SlotDetail slotDetail;
    }
}
