using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using emate.efc.xml;

namespace tmsitalia.ccskd.Xml
{
    public class FuncKeysType : emate.efc.xml.XmlType
    {
        public FuncKeysType(emate.efc.xml.XmlType parent)
        {
            this.Parent = parent;
            this.m_fkeys = new Dictionary<FK, FuncKeyType>();
        }

        Dictionary<FK, FuncKeyType> m_fkeys;
        public Dictionary<FK, FuncKeyType> Map
        {
            get { return m_fkeys; }
        }

        public override void Load(XmlNode parentNode, XmlNamespaceManager nsmgr)
        {
            // FuncKeys elements
            m_fkeys.Clear();
            foreach (XmlNode item in parentNode.SelectNodes("ccs:FuncKeys", nsmgr))
            {
                FuncKeyType funcKey = new FuncKeyType(this);
                funcKey.Load(item, nsmgr);
                m_fkeys.Add(funcKey.Key, funcKey);
            }
        }

        public FuncKeyType Lookup(KeyEventArgs e)
        {
            FK fk = FuncKeyType.KeyFromCode(e.KeyCode);

            try
            {
                return m_fkeys[fk];
            }
            catch (Exception)
            {
                // Nothing todo
            }

            return null;
        }

        public Func LookupFunc(KeyEventArgs e)
        {
            FK fk = FuncKeyType.KeyFromCode(e.KeyCode);

            try
            {
                FuncKeyType item = m_fkeys[fk];
                return item.Function;
            }
            catch (Exception)
            {
                // Nothing todo
            }

            return Func.NULL;
        }
    }
}
