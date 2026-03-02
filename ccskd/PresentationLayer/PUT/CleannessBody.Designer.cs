namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class CleannessBody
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
            this.cleanOption = new tmsitalia.ccskd.PresentationLayer.PUT.CleannessOption();
            this.cleanDetail = new tmsitalia.ccskd.PresentationLayer.PUT.CleannessDetail();
            this.SuspendLayout();
            // 
            // sC13ListOption1
            // 
            this.cleanOption.Location = new System.Drawing.Point(400, 0);
            this.cleanOption.Name = "sC13ListOption1";
            this.cleanOption.Size = new System.Drawing.Size(400, 348);
            this.cleanOption.TabIndex = 0;
            // 
            // sC13Text1
            // 
            this.cleanDetail.Location = new System.Drawing.Point(0, 0);
            this.cleanDetail.Name = "sC13Text1";
            this.cleanDetail.Size = new System.Drawing.Size(400, 348);
            this.cleanDetail.TabIndex = 1;
            // 
            // SC13Body
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.cleanDetail);
            this.Controls.Add(this.cleanOption);
            this.Name = "SC13Body";
            this.Size = new System.Drawing.Size(800, 348);
            this.ResumeLayout(false);

        }

        #endregion

        private CleannessOption cleanOption;
        private CleannessDetail cleanDetail;
    }
}
