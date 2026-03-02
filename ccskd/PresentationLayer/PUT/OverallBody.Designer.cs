namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class OverallBody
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
            this.overallOption = new tmsitalia.ccskd.PresentationLayer.PUT.OverallOption();
            this.overallDetail = new tmsitalia.ccskd.PresentationLayer.PUT.OverallDetail();
            this.SuspendLayout();
            // 
            // cS12ListOption1
            // 
            this.overallOption.Location = new System.Drawing.Point(400, 0);
            this.overallOption.Name = "cS12ListOption1";
            this.overallOption.Size = new System.Drawing.Size(400, 348);
            this.overallOption.TabIndex = 0;
            // 
            // sC12Text1
            // 
            this.overallDetail.Location = new System.Drawing.Point(0, 0);
            this.overallDetail.Name = "sC12Text1";
            this.overallDetail.Size = new System.Drawing.Size(400, 348);
            this.overallDetail.TabIndex = 1;
            // 
            // SC12Body
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.overallDetail);
            this.Controls.Add(this.overallOption);
            this.Name = "SC12Body";
            this.Size = new System.Drawing.Size(800, 348);
            this.ResumeLayout(false);

        }

        #endregion

        private OverallOption overallOption;
        private OverallDetail overallDetail;
    }
}
