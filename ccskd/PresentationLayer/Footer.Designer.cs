using System.Drawing;
namespace tmsitalia.ccskd.PresentationLayer
{
    partial class Footer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Footer));
            this.lblFooter = new System.Windows.Forms.Label();
            this.labVers = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblFooter
            // 
            resources.ApplyResources(this.lblFooter, "lblFooter");
            this.lblFooter.BackColor = System.Drawing.Color.White;
            this.lblFooter.Name = "lblFooter";
            // 
            // labVers
            // 
            resources.ApplyResources(this.labVers, "labVers");
            this.labVers.Name = "labVers";
            // 
            // Footer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.labVers);
            this.Controls.Add(this.lblFooter);
            this.Name = "Footer";
            resources.ApplyResources(this, "$this");
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label labVers;
    }
}
