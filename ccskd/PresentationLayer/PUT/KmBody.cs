using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    public partial class KmBody : UserControl
    {
        public enum KmState { ENTER };

        public class KmEventArgs : EventArgs
        {
            public KmEventArgs(int km)
            {
                this.km = km;
            }

            public int km;
        }

        public delegate void KmEventHandler(object sender, KmEventArgs args);
        public event KmEventHandler KmEntered;
        public event EventHandler KmAborted;

        private KmDetail m_kmDetail;
        private String m_km;
        private KmState m_kmState;
        private int m_kmMaxSize = 7;
        private int m_ticks;

        public KmBody()
        {
            InitializeComponent();

            m_km = String.Empty;
            m_kmState = KmState.ENTER;

            m_kmDetail = new KmDetail();
            SetDetail(m_kmDetail);
            AbortTimeout = 10; // Default timeout seconds

            keyb.KeyboardPressed += new Keyboard.KeyboardEventHandler(keyb_KeyboardPressed);
        }

        public String KeybeepSound
        {
            get { return keyb.KeybeepSound; }
            set { keyb.KeybeepSound = value; }
        }

        public int AbortTimeout { get; set; }

        public void OneTick()
        {
            if (m_ticks++ >= AbortTimeout)
                FireKmAborted();
        }

        public void KmEnter()
        {
            m_ticks = 0;
            m_km = String.Empty;
            m_kmState = KmState.ENTER;
            m_kmDetail.SetKm(m_km);
            SetDetail(m_kmDetail);
        }

        void SetDetail(UserControl ctrl)
        {
            ctrl.Dock = DockStyle.Fill;
            LeftPanel.Controls.Clear();
            LeftPanel.Controls.Add(ctrl);
            LeftPanel.Show();
        }

        protected void FireKmAborted()
        {
            m_ticks = 0;
            if (KmAborted != null)
                KmAborted(this, new EventArgs());
        }

        protected void FireKmAccepted(String km)
        {
            m_ticks = 0;
            if (String.IsNullOrEmpty(km))
                return;

            if (KmEntered != null)
                KmEntered(this, new KmEventArgs(int.Parse(km)));
        }

        void KmAddChar(Char ch)
        {
            m_ticks = 0;
            if (m_km.Length >= m_kmMaxSize)
                return;

            m_km += ch;
            m_kmDetail.SetKm(m_km);
            if (m_kmState != KmState.ENTER)
            {
                m_kmState = KmState.ENTER;
                SetDetail(m_kmDetail);
            }
        }

        void KmDelChar()
        {
            m_ticks = 0;
            if (m_km.Length > 0)
                m_km = m_km.Remove(m_km.Length - 1, 1);
            m_kmDetail.SetKm(m_km);
        }

        void keyb_KeyboardPressed(object sender, Keyboard.KeyboardEventArgs args)
        {
            switch (args.kp)
            {
                case Keyboard.KP.KP0:
                    KmAddChar('0');
                    break;
                case Keyboard.KP.KP1:
                    KmAddChar('1');
                    break;
                case Keyboard.KP.KP2:
                    KmAddChar('2');
                    break;
                case Keyboard.KP.KP3:
                    KmAddChar('3');
                    break;
                case Keyboard.KP.KP4:
                    KmAddChar('4');
                    break;
                case Keyboard.KP.KP5:
                    KmAddChar('5');
                    break;
                case Keyboard.KP.KP6:
                    KmAddChar('6');
                    break;
                case Keyboard.KP.KP7:
                    KmAddChar('7');
                    break;
                case Keyboard.KP.KP8:
                    KmAddChar('8');
                    break;
                case Keyboard.KP.KP9:
                    KmAddChar('9');
                    break;
                case Keyboard.KP.CANC:
                    KmDelChar();
                    break;
                case Keyboard.KP.OK:
                    FireKmAccepted(m_km);
                    break;
            }
        }
    }
}
