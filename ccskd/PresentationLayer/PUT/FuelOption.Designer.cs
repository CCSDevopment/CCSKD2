namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class FuelOption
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FuelOption));
            this.btnFull = new System.Windows.Forms.Button();
            this.btnAlmostFull = new System.Windows.Forms.Button();
            this.btnHalf = new System.Windows.Forms.Button();
            this.btnAlmostEmpty = new System.Windows.Forms.Button();
            this.btnReserve = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnFull
            // 
            resources.ApplyResources(this.btnFull, "btnFull");
            this.btnFull.BackColor = System.Drawing.Color.Green;
            this.btnFull.ForeColor = System.Drawing.Color.White;
            this.btnFull.Name = "btnFull";
            this.btnFull.Click += new System.EventHandler(this.btnFull_Click);
            // 
            // btnAlmostFull
            // 
            resources.ApplyResources(this.btnAlmostFull, "btnAlmostFull");
            this.btnAlmostFull.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAlmostFull.ForeColor = System.Drawing.Color.White;
            this.btnAlmostFull.Name = "btnAlmostFull";
            this.btnAlmostFull.Click += new System.EventHandler(this.btnAlmostFull_Click);
            // 
            // btnHalf
            // 
            resources.ApplyResources(this.btnHalf, "btnHalf");
            this.btnHalf.BackColor = System.Drawing.Color.Orange;
            this.btnHalf.ForeColor = System.Drawing.Color.White;
            this.btnHalf.Name = "btnHalf";
            this.btnHalf.Click += new System.EventHandler(this.btnHalf_Click);
            // 
            // btnAlmostEmpty
            // 
            resources.ApplyResources(this.btnAlmostEmpty, "btnAlmostEmpty");
            this.btnAlmostEmpty.BackColor = System.Drawing.Color.OrangeRed;
            this.btnAlmostEmpty.ForeColor = System.Drawing.Color.White;
            this.btnAlmostEmpty.Name = "btnAlmostEmpty";
            this.btnAlmostEmpty.Click += new System.EventHandler(this.btnAlmostEmpty_Click);
            // 
            // btnReserve
            // 
            resources.ApplyResources(this.btnReserve, "btnReserve");
            this.btnReserve.BackColor = System.Drawing.Color.Brown;
            this.btnReserve.ForeColor = System.Drawing.Color.White;
            this.btnReserve.Name = "btnReserve";
            this.btnReserve.Click += new System.EventHandler(this.btnReserve_Click);
            // 
            // FuelOption
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnReserve);
            this.Controls.Add(this.btnAlmostEmpty);
            this.Controls.Add(this.btnHalf);
            this.Controls.Add(this.btnAlmostFull);
            this.Controls.Add(this.btnFull);
            this.Name = "FuelOption";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFull;
        private System.Windows.Forms.Button btnAlmostFull;
        private System.Windows.Forms.Button btnHalf;
        private System.Windows.Forms.Button btnAlmostEmpty;
        private System.Windows.Forms.Button btnReserve;
    }
}
