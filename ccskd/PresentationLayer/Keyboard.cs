using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using emate.efc.utils;

namespace tmsitalia.ccskd.PresentationLayer
{
    public partial class Keyboard : UserControl
    {
        public enum KP { KP0, KP1, KP2, KP3, KP4, KP5, KP6, KP7, KP8, KP9, OK, CANC};

        public class KeyboardEventArgs : EventArgs
        {
            public KeyboardEventArgs(KP kp)
            {
                this.kp = kp;
            }

            public KP kp;
        }

        public delegate void KeyboardEventHandler(object sender, KeyboardEventArgs args);
        public event KeyboardEventHandler KeyboardPressed;

        public Keyboard()
        {
            InitializeComponent();
        }

        public String KeybeepSound { get; set; }

        protected void FireKeyboard(KP kp)
        {
            if (!String.IsNullOrEmpty(KeybeepSound))
                Sound.PlayFilenameSound(KeybeepSound);
            if (KeyboardPressed != null)
                KeyboardPressed(this, new KeyboardEventArgs(kp));
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP0);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP1);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP2);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP3);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP4);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP5);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP6);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP7);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP8);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.KP9);
        }

        private void btnCanc_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.CANC);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            FireKeyboard(KP.OK);
        }
    }
}
