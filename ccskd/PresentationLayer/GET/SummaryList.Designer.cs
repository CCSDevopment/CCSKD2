namespace tmsitalia.ccskd.PresentationLayer.GET
{
    partial class SummaryList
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
            this.lblKm = new tmsitalia.ccskd.RitchLabel();
            this.lblFuelQuantity = new tmsitalia.ccskd.RitchLabel();
            this.lblOverall = new tmsitalia.ccskd.RitchLabel();
            this.lblClean = new tmsitalia.ccskd.RitchLabel();
            this.lblSlot = new tmsitalia.ccskd.RitchLabel();
            this.SuspendLayout();
            // 
            // lblKm
            // 
            this.lblKm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKm.BackColor = System.Drawing.Color.White;
            this.lblKm.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblKm.ForeColor = System.Drawing.Color.Black;
            this.lblKm.Location = new System.Drawing.Point(20, 19);
            this.lblKm.Name = "lblKm";
            this.lblKm.Size = new System.Drawing.Size(297, 36);
            this.lblKm.TabIndex = 4;
            // 
            // lblFuelQuantity
            // 
            this.lblFuelQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFuelQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lblFuelQuantity.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblFuelQuantity.ForeColor = System.Drawing.Color.White;
            this.lblFuelQuantity.Location = new System.Drawing.Point(20, 69);
            this.lblFuelQuantity.Name = "lblFuelQuantity";
            this.lblFuelQuantity.Size = new System.Drawing.Size(297, 36);
            this.lblFuelQuantity.TabIndex = 3;
            // 
            // lblOverall
            // 
            this.lblOverall.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOverall.BackColor = System.Drawing.Color.Transparent;
            this.lblOverall.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblOverall.ForeColor = System.Drawing.Color.White;
            this.lblOverall.Location = new System.Drawing.Point(20, 119);
            this.lblOverall.Name = "lblOverall";
            this.lblOverall.Size = new System.Drawing.Size(297, 36);
            this.lblOverall.TabIndex = 2;
            // 
            // lblClean
            // 
            this.lblClean.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClean.BackColor = System.Drawing.Color.Transparent;
            this.lblClean.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblClean.ForeColor = System.Drawing.Color.White;
            this.lblClean.Location = new System.Drawing.Point(20, 169);
            this.lblClean.Name = "lblClean";
            this.lblClean.Size = new System.Drawing.Size(297, 36);
            this.lblClean.TabIndex = 1;
            // 
            // lblSlot
            // 
            this.lblSlot.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSlot.BackColor = System.Drawing.Color.White;
            this.lblSlot.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblSlot.ForeColor = System.Drawing.Color.Black;
            this.lblSlot.Location = new System.Drawing.Point(20, 219);
            this.lblSlot.Name = "lblSlot";
            this.lblSlot.Size = new System.Drawing.Size(297, 36);
            this.lblSlot.TabIndex = 0;
            // 
            // ReportList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lblSlot);
            this.Controls.Add(this.lblClean);
            this.Controls.Add(this.lblOverall);
            this.Controls.Add(this.lblFuelQuantity);
            this.Controls.Add(this.lblKm);
            this.Name = "ReportList";
            this.Size = new System.Drawing.Size(372, 275);
            this.ResumeLayout(false);

        }

        #endregion

        private RitchLabel lblKm;
        private RitchLabel lblFuelQuantity;
        private RitchLabel lblOverall;
        private RitchLabel lblClean;
        private RitchLabel lblSlot;
    }
}
