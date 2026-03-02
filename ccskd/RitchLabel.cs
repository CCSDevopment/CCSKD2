using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using emate.efc.utils;

namespace tmsitalia.ccskd
{
    public partial class RitchLabel : UserControl
    {
        public RitchLabel()
        {
            InitializeComponent();
        }

        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle rect;

            Pen pen = new Pen(Color.Maroon);
            pen.Width = 2;
            rect = ClientRectangle;
            rect.Inflate(-1, -1);
            rect.Width--;
            rect.Height--;
            e.Graphics.DrawRectangle(pen, rect);

            Font font = this.Font;
            Size size = Graph.MeasureString(e.Graphics, Text, font, ClientRectangle, Graph.DT_CENTER | Graph.DT_WORDBREAK);
            rect = ClientRectangle;
            rect.Y = (ClientRectangle.Height - size.Height) / 2;
            Graph.DrawString(e.Graphics, Text, font, BackColor, ForeColor, rect, Graph.DT_CENTER | Graph.DT_WORDBREAK);
        }
    }
}
