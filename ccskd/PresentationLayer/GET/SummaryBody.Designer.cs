namespace tmsitalia.ccskd.PresentationLayer.GET
{
    partial class SummaryBody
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SummaryBody));
            this.btnReset = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.reportList = new tmsitalia.ccskd.PresentationLayer.GET.SummaryList();
            this.reportDetail = new tmsitalia.ccskd.PresentationLayer.GET.SummaryDetail();
            this.SuspendLayout();
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(100)))));
            resources.ApplyResources(this.btnReset, "btnReset");
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Name = "btnReset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(100)))));
            resources.ApplyResources(this.btnProceed, "btnProceed");
            this.btnProceed.ForeColor = System.Drawing.Color.White;
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // reportList
            // 
            resources.ApplyResources(this.reportList, "reportList");
            this.reportList.Name = "reportList";
            // 
            // reportDetail
            // 
            resources.ApplyResources(this.reportDetail, "reportDetail");
            this.reportDetail.Name = "reportDetail";
            // 
            // SummaryBody
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.reportDetail);
            this.Controls.Add(this.reportList);
            this.Controls.Add(this.btnProceed);
            this.Controls.Add(this.btnReset);
            this.Name = "SummaryBody";
            resources.ApplyResources(this, "$this");
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnProceed;
        private SummaryList reportList;
        private SummaryDetail reportDetail;
    }
}
