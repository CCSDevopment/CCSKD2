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
    public partial class SlotBody : UserControl
    {
        public class SlotEventArgs : EventArgs
        {
            public SlotEventArgs(String slot)
            {
                this.slot = slot;
            }

            public String slot;
        }

        public delegate void SlotEventHandler(object sender, SlotEventArgs args);
        public event SlotEventHandler SlotEntered;
        public event EventHandler SlotAborted;

        private String m_slot;
        private int m_slotMaxSize = 6;
        private int m_ticks;

        public SlotBody()
        {
            InitializeComponent();

            m_slot = String.Empty;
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
                FireSlotAborted();
        }

        public void SlotEnter()
        {
            m_ticks = 0;
            m_slot = String.Empty;
            slotDetail.SetSlot(m_slot);
        }

        protected void FireSlotAborted()
        {
            m_ticks = 0;
            if (SlotAborted != null)
                SlotAborted(this, new EventArgs());
        }

        protected void FireSlotAccepted(String slot)
        {
            m_ticks = 0;
            if (String.IsNullOrEmpty(slot))
                return;

            if (SlotEntered != null)
                SlotEntered(this, new SlotEventArgs(slot));
        }

        void SlotAddChar(Char ch)
        {
            m_ticks = 0;
            if (m_slot.Length >= m_slotMaxSize)
                return;

            m_slot += ch;
            slotDetail.SetSlot(m_slot);
        }

        void SlotDelChar()
        {
            m_ticks = 0;
            if (m_slot.Length > 0)
                m_slot = m_slot.Remove(m_slot.Length - 1, 1);
            slotDetail.SetSlot(m_slot);
        }

        void keyb_KeyboardPressed(object sender, Keyboard.KeyboardEventArgs args)
        {
            switch (args.kp)
            {
                case Keyboard.KP.KP0:
                    SlotAddChar('0');
                    break;
                case Keyboard.KP.KP1:
                    SlotAddChar('1');
                    break;
                case Keyboard.KP.KP2:
                    SlotAddChar('2');
                    break;
                case Keyboard.KP.KP3:
                    SlotAddChar('3');
                    break;
                case Keyboard.KP.KP4:
                    SlotAddChar('4');
                    break;
                case Keyboard.KP.KP5:
                    SlotAddChar('5');
                    break;
                case Keyboard.KP.KP6:
                    SlotAddChar('6');
                    break;
                case Keyboard.KP.KP7:
                    SlotAddChar('7');
                    break;
                case Keyboard.KP.KP8:
                    SlotAddChar('8');
                    break;
                case Keyboard.KP.KP9:
                    SlotAddChar('9');
                    break;
                case Keyboard.KP.CANC:
                    SlotDelChar();
                    break;
                case Keyboard.KP.OK:
                    FireSlotAccepted(m_slot);
                    break;
            }
        }
    }
}
