namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class CleannessOption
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CleannessOption));
            this.btnDirty = new System.Windows.Forms.Button();
            this.btnDirtyOut = new System.Windows.Forms.Button();
            this.btnDirtyIn = new System.Windows.Forms.Button();
            this.btnClean = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDirty
            // 
            resources.ApplyResources(this.btnDirty, "btnDirty");
            this.btnDirty.BackColor = System.Drawing.Color.Brown;
            this.btnDirty.ForeColor = System.Drawing.Color.White;
            this.btnDirty.Name = "btnDirty";
            this.btnDirty.Click += new System.EventHandler(this.btnDirty_Click);
            // 
            // btnDirtyOut
            // 
            resources.ApplyResources(this.btnDirtyOut, "btnDirtyOut");
            this.btnDirtyOut.BackColor = System.Drawing.Color.Orange;
            this.btnDirtyOut.ForeColor = System.Drawing.Color.White;
            this.btnDirtyOut.Name = "btnDirtyOut";
            this.btnDirtyOut.Click += new System.EventHandler(this.btnDirtyOut_Click);
            // 
            // btnDirtyIn
            // 
            resources.ApplyResources(this.btnDirtyIn, "btnDirtyIn");
            this.btnDirtyIn.BackColor = System.Drawing.Color.Orange;
            this.btnDirtyIn.ForeColor = System.Drawing.Color.White;
            this.btnDirtyIn.Name = "btnDirtyIn";
            this.btnDirtyIn.Click += new System.EventHandler(this.btnDirtyIn_Click);
            // 
            // btnClean
            // 
            resources.ApplyResources(this.btnClean, "btnClean");
            this.btnClean.BackColor = System.Drawing.Color.LimeGreen;
            this.btnClean.ForeColor = System.Drawing.Color.White;
            this.btnClean.Name = "btnClean";
            this.btnClean.Click += new System.EventHandler(this.btnClean_Click);
            // 
            // CleannessOption
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnDirty);
            this.Controls.Add(this.btnDirtyOut);
            this.Controls.Add(this.btnDirtyIn);
            this.Controls.Add(this.btnClean);
            this.Name = "CleannessOption";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDirty;
        private System.Windows.Forms.Button btnDirtyOut;
        private System.Windows.Forms.Button btnDirtyIn;
        private System.Windows.Forms.Button btnClean;
    }
}
