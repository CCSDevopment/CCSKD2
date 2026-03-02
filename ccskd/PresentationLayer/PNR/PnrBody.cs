using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer.PNR
{
    public partial class PnrBody : UserControl
    {
        private PnrEnterDetail m_pnrEnterDetail;
        private PnrPasswordDetail m_pnrPasswordDetail;
        private PnrFailedDetail m_pnrFailedDetail;
        private PnrFiredDetail m_pnrFiredDetail;

        public enum PnrState { ENTER, FAILED, FIRED, PASSWORD };

        public class PnrEventArgs : EventArgs
        {
            public PnrEventArgs(String pnr, PnrState state)
            {
                this.PNR = pnr;
                this.State = state;
            }

            public String PNR;
            public PnrState State;
        }

        public delegate void PnrEventHandler(object sender, PnrEventArgs args);
        public event PnrEventHandler PnrEntered;

        public event EventHandler PnrAborted;

        private String m_pnr;
        private PnrState m_pnrState;
        private int m_ticks;

        public PnrBody()
        {
            InitializeComponent();

            m_pnr = String.Empty;
            m_pnrState = PnrState.ENTER;

            m_pnrEnterDetail = new PnrEnterDetail();
            m_pnrPasswordDetail = new PnrPasswordDetail();
            m_pnrFailedDetail = new PnrFailedDetail();
            m_pnrFiredDetail = new PnrFiredDetail();

            SetDetail(m_pnrEnterDetail, "PNR");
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
                FirePnrAborted();
        }

        public void PnrEnter()
        {
            m_ticks = 0;
            m_pnr = String.Empty;
            m_pnrState = PnrState.ENTER;
            m_pnrEnterDetail.SetPnr(m_pnr);
            SetDetail(m_pnrEnterDetail,"PNR");
        }

        public void PnrPassword()
        {
            m_ticks = 0;
            m_pnr = String.Empty;
            m_pnrState = PnrState.PASSWORD;
            m_pnrPasswordDetail.SetPnr(m_pnr);
            SetDetail(m_pnrPasswordDetail, "PNR");
        }

        public void PnrFailed(string Calling)
        {
            m_ticks = 0;
            m_pnr = String.Empty;
            m_pnrState = PnrState.FAILED;
            SetDetail(m_pnrFailedDetail, Calling);
        }

        public void PnrFired(string Caller)
        {
            m_ticks = 0;
            m_pnr = String.Empty;
            m_pnrState = PnrState.FIRED;
            SetDetail(m_pnrFiredDetail, Caller);
        }

        void SetDetail(UserControl ctrl, string Caller)
        {
            //if (Caller.Equals("BADGE"))
            //{               
            //    ctrl = new PnrFiredDetail();
            //    LeftPanel = new System.Windows.Forms.Panel();
            //}

            ctrl.Dock = DockStyle.Fill;

            LeftPanel.Controls.Clear();
            LeftPanel.Controls.Add(ctrl);
            LeftPanel.Show();
        }

        protected void FirePnrAccepted(String pnr)
        {
            m_ticks = 0;
            if (PnrEntered != null)
                PnrEntered(this, new PnrEventArgs(pnr, m_pnrState));
        }

        protected void FirePnrAborted()
        {
            m_ticks = 0;
            if (PnrAborted != null)
                PnrAborted(this, new EventArgs());
        }

        void PnrAddChar(Char ch)
        {
            m_ticks = 0;
            if (m_pnr.Length == 12)
                return;
            m_pnr += ch;
            if (m_pnrState == PnrState.PASSWORD)
                m_pnrPasswordDetail.SetPnr(new String('*', m_pnr.Length));
            else
            {
                m_pnrEnterDetail.SetPnr(m_pnr);
                if (m_pnrState != PnrState.ENTER)
                {
                    m_pnrState = PnrState.ENTER;
                    SetDetail(m_pnrEnterDetail, "PNR");
                }
            }
        }

        void PnrDelChar()
        {
            m_ticks = 0;
            if (m_pnr.Length > 0)
                m_pnr = m_pnr.Remove(m_pnr.Length - 1, 1);
            if (m_pnrState == PnrState.PASSWORD)
                m_pnrPasswordDetail.SetPnr(new String('*', m_pnr.Length));
            else
                m_pnrEnterDetail.SetPnr(m_pnr);
        }

        void keyb_KeyboardPressed(object sender, Keyboard.KeyboardEventArgs args)
        {
            switch (args.kp)
            {
                case Keyboard.KP.KP0:
                    PnrAddChar('0');
                    break;
                case Keyboard.KP.KP1:
                    PnrAddChar('1');
                    break;
                case Keyboard.KP.KP2:
                    PnrAddChar('2');
                    break;
                case Keyboard.KP.KP3:
                    PnrAddChar('3');
                    break;
                case Keyboard.KP.KP4:
                    PnrAddChar('4');
                    break;
                case Keyboard.KP.KP5:
                    PnrAddChar('5');
                    break;
                case Keyboard.KP.KP6:
                    PnrAddChar('6');
                    break;
                case Keyboard.KP.KP7:
                    PnrAddChar('7');
                    break;
                case Keyboard.KP.KP8:
                    PnrAddChar('8');
                    break;
                case Keyboard.KP.KP9:
                    PnrAddChar('9');
                    break;
                case Keyboard.KP.CANC:
                    PnrDelChar();
                    break;
                case Keyboard.KP.OK:
                    FirePnrAccepted(m_pnr);
                    break;
            }
        }
    }
}
