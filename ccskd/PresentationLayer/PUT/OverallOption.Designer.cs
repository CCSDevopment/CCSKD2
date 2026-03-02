namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class OverallOption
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OverallOption));
            this.btnFault = new System.Windows.Forms.Button();
            this.btnDefective = new System.Windows.Forms.Button();
            this.btnSuper = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnFault
            // 
            resources.ApplyResources(this.btnFault, "btnFault");
            this.btnFault.BackColor = System.Drawing.Color.Brown;
            this.btnFault.ForeColor = System.Drawing.Color.White;
            this.btnFault.Name = "btnFault";
            this.btnFault.Click += new System.EventHandler(this.btnFault_Click);
            // 
            // btnDefective
            // 
            resources.ApplyResources(this.btnDefective, "btnDefective");
            this.btnDefective.BackColor = System.Drawing.Color.Orange;
            this.btnDefective.ForeColor = System.Drawing.Color.White;
            this.btnDefective.Name = "btnDefective";
            this.btnDefective.Click += new System.EventHandler(this.btnDefective_Click);
            // 
            // btnSuper
            // 
            resources.ApplyResources(this.btnSuper, "btnSuper");
            this.btnSuper.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSuper.ForeColor = System.Drawing.Color.White;
            this.btnSuper.Name = "btnSuper";
            this.btnSuper.Click += new System.EventHandler(this.btnSuper_Click);
            // 
            // OverallOption
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnFault);
            this.Controls.Add(this.btnDefective);
            this.Controls.Add(this.btnSuper);
            this.Name = "OverallOption";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFault;
        private System.Windows.Forms.Button btnDefective;
        private System.Windows.Forms.Button btnSuper;
    }
}
