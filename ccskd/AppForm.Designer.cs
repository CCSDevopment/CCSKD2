namespace tmsitalia.ccskd
{
    partial class AppForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AppForm));
            this.TopPanel = new System.Windows.Forms.Panel();
            this.headerCCS = new tmsitalia.ccskd.PresentationLayer.Header();
            this.BottonPanel = new System.Windows.Forms.Panel();
            this.footerCCS = new tmsitalia.ccskd.PresentationLayer.Footer();
            this.BodyPanel = new System.Windows.Forms.Panel();
            this.TopPanel.SuspendLayout();
            this.BottonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // TopPanel
            // 
            resources.ApplyResources(this.TopPanel, "TopPanel");
            this.TopPanel.BackColor = System.Drawing.Color.Transparent;
            this.TopPanel.Controls.Add(this.headerCCS);
            this.TopPanel.Name = "TopPanel";
            // 
            // headerCCS
            // 
            resources.ApplyResources(this.headerCCS, "headerCCS");
            this.headerCCS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(3)))), ((int)(((byte)(0)))));
            this.headerCCS.Name = "headerCCS";
            // 
            // BottonPanel
            // 
            resources.ApplyResources(this.BottonPanel, "BottonPanel");
            this.BottonPanel.BackColor = System.Drawing.Color.Transparent;
            this.BottonPanel.Controls.Add(this.footerCCS);
            this.BottonPanel.Name = "BottonPanel";
            // 
            // footerCCS
            // 
            resources.ApplyResources(this.footerCCS, "footerCCS");
            this.footerCCS.BackColor = System.Drawing.Color.White;
            this.footerCCS.Name = "footerCCS";
            // 
            // BodyPanel
            // 
            resources.ApplyResources(this.BodyPanel, "BodyPanel");
            this.BodyPanel.BackColor = System.Drawing.Color.Red;
            this.BodyPanel.Name = "BodyPanel";
            // 
            // AppForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.Color.White;
            this.ControlBox = false;
            this.Controls.Add(this.BodyPanel);
            this.Controls.Add(this.BottonPanel);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AppForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AppForm_Load);
            this.TopPanel.ResumeLayout(false);
            this.BottonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel TopPanel;
        private tmsitalia.ccskd.PresentationLayer.Header headerCCS;
        private System.Windows.Forms.Panel BottonPanel;
        private tmsitalia.ccskd.PresentationLayer.Footer footerCCS;
        private System.Windows.Forms.Panel BodyPanel;
    }
}

