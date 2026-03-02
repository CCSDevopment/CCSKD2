namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class PutinKeyBody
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PutinKeyBody));
            this.lblMessage1 = new System.Windows.Forms.Label();
            this.lblMessage2 = new System.Windows.Forms.Label();
            this.lblMessage3 = new System.Windows.Forms.Label();
            this.lblWait = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMessage1
            // 
            resources.ApplyResources(this.lblMessage1, "lblMessage1");
            this.lblMessage1.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessage1.Name = "lblMessage1";
            // 
            // lblMessage2
            // 
            resources.ApplyResources(this.lblMessage2, "lblMessage2");
            this.lblMessage2.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessage2.Name = "lblMessage2";
            // 
            // lblMessage3
            // 
            resources.ApplyResources(this.lblMessage3, "lblMessage3");
            this.lblMessage3.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessage3.Name = "lblMessage3";
            // 
            // lblWait
            // 
            resources.ApplyResources(this.lblWait, "lblWait");
            this.lblWait.Name = "lblWait";
            // 
            // PutinKeyBody
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lblWait);
            this.Controls.Add(this.lblMessage3);
            this.Controls.Add(this.lblMessage2);
            this.Controls.Add(this.lblMessage1);
            this.Name = "PutinKeyBody";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMessage1;
        private System.Windows.Forms.Label lblMessage2;
        private System.Windows.Forms.Label lblMessage3;
        private System.Windows.Forms.Label lblWait;
    }
}
