extern alias ms;
using cm = ms::System.ComponentModel;
using System.Globalization;

namespace System.ComponentModel
{
    public class ComponentResourceManager : cm.ComponentResourceManager
    {
        private static CultureInfo m_cultureInfo;

        public ComponentResourceManager(Type type) : base(type) { }

        public override void ApplyResources(object value, string objectName, CultureInfo culture)
        {
            if (culture == null)
            {
                culture = m_cultureInfo;
            }
            base.ApplyResources(value, objectName, culture);
        }

        public static CultureInfo Culture
        {
            get { return m_cultureInfo; }
            set { m_cultureInfo = value; }
        }
    }
}
