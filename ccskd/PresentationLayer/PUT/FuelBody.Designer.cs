namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    partial class FuelBody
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
            this.fuelOption = new tmsitalia.ccskd.PresentationLayer.PUT.FuelOption();
            this.fuelDetail = new tmsitalia.ccskd.PresentationLayer.PUT.FuelDetail();
            this.SuspendLayout();
            // 
            // sC11ListOption1
            // 
            this.fuelOption.Location = new System.Drawing.Point(400, 0);
            this.fuelOption.Name = "sC11ListOption1";
            this.fuelOption.Size = new System.Drawing.Size(400, 348);
            this.fuelOption.TabIndex = 0;
            // 
            // sC11Text1
            // 
            this.fuelDetail.Location = new System.Drawing.Point(0, 0);
            this.fuelDetail.Name = "sC11Text1";
            this.fuelDetail.Size = new System.Drawing.Size(400, 348);
            this.fuelDetail.TabIndex = 1;
            // 
            // SC11Body
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.fuelDetail);
            this.Controls.Add(this.fuelOption);
            this.Name = "SC11Body";
            this.Size = new System.Drawing.Size(800, 348);
            this.ResumeLayout(false);

        }

        #endregion

        private FuelOption fuelOption;
        private FuelDetail fuelDetail;
    }
}
