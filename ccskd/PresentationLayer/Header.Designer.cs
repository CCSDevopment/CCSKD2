namespace tmsitalia.ccskd.PresentationLayer
{
    partial class Header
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Header));
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.picBatteryState = new System.Windows.Forms.PictureBox();
            this.picPowerState = new System.Windows.Forms.PictureBox();
            this.picOnline = new System.Windows.Forms.PictureBox();
            this.labLastUptime = new System.Windows.Forms.Label();
            this.panelLastUptime = new System.Windows.Forms.Panel();
            this.picLastUptime = new System.Windows.Forms.PictureBox();
            this.panelLastUptime.SuspendLayout();
            this.SuspendLayout();
            // 
            // pctLogo
            // 
            this.pctLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(3)))), ((int)(((byte)(0)))));
            this.pctLogo.Image = ((System.Drawing.Image)(resources.GetObject("pctLogo.Image")));
            this.pctLogo.Location = new System.Drawing.Point(3, 3);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(347, 100);
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(356, 75);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(441, 27);
            this.lblDate.Text = "Mercoledì, 30 Settembre 2015 09:58:32";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // picBatteryState
            // 
            this.picBatteryState.Image = ((System.Drawing.Image)(resources.GetObject("picBatteryState.Image")));
            this.picBatteryState.Location = new System.Drawing.Point(711, 3);
            this.picBatteryState.Name = "picBatteryState";
            this.picBatteryState.Size = new System.Drawing.Size(40, 30);
            // 
            // picPowerState
            // 
            this.picPowerState.Image = ((System.Drawing.Image)(resources.GetObject("picPowerState.Image")));
            this.picPowerState.Location = new System.Drawing.Point(757, 3);
            this.picPowerState.Name = "picPowerState";
            this.picPowerState.Size = new System.Drawing.Size(40, 30);
            // 
            // picOnline
            // 
            this.picOnline.Location = new System.Drawing.Point(665, 3);
            this.picOnline.Name = "picOnline";
            this.picOnline.Size = new System.Drawing.Size(40, 30);
            // 
            // labLastUptime
            // 
            this.labLastUptime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labLastUptime.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Regular);
            this.labLastUptime.ForeColor = System.Drawing.Color.DarkGray;
            this.labLastUptime.Location = new System.Drawing.Point(167, 1);
            this.labLastUptime.Name = "labLastUptime";
            this.labLastUptime.Size = new System.Drawing.Size(270, 28);
            this.labLastUptime.Text = "PNR non aggiornati da {0}";
            this.labLastUptime.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // panelLastUptime
            // 
            this.panelLastUptime.BackColor = System.Drawing.Color.Red;
            this.panelLastUptime.Controls.Add(this.picLastUptime);
            this.panelLastUptime.Controls.Add(this.labLastUptime);
            this.panelLastUptime.Location = new System.Drawing.Point(356, 44);
            this.panelLastUptime.Name = "panelLastUptime";
            this.panelLastUptime.Size = new System.Drawing.Size(441, 28);
            // 
            // picLastUptime
            // 
            this.picLastUptime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picLastUptime.Image = ((System.Drawing.Image)(resources.GetObject("picLastUptime.Image")));
            this.picLastUptime.Location = new System.Drawing.Point(161, 2);
            this.picLastUptime.Name = "picLastUptime";
            this.picLastUptime.Size = new System.Drawing.Size(20, 20);
            // 
            // Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(3)))), ((int)(((byte)(0)))));
            this.Controls.Add(this.panelLastUptime);
            this.Controls.Add(this.picOnline);
            this.Controls.Add(this.picPowerState);
            this.Controls.Add(this.picBatteryState);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.pctLogo);
            this.Name = "Header";
            this.Size = new System.Drawing.Size(800, 106);
            this.panelLastUptime.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.PictureBox picBatteryState;
        private System.Windows.Forms.PictureBox picPowerState;
        private System.Windows.Forms.PictureBox picOnline;
        private System.Windows.Forms.Label labLastUptime;
        private System.Windows.Forms.Panel panelLastUptime;
        private System.Windows.Forms.PictureBox picLastUptime;
    }
}
