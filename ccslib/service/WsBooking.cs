using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using CodeBetter.Json;
using System.Xml.Linq;
using log4net;
using Rebex.Net;

namespace tmsitalia.ccs.webcall
{
    public class WsBooking
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(WsBooking));

        private WebProxy m_proxy;

        public class JBookingResult
        {
            JBookingResult() { }

            public int retcode;
            public JBookingData data;
        }

        public class JBookingData
        {
            JBookingData() { }

            public JBooking[] Booking;
        }

        public class JBooking
        {
            public string pnr;
            public string idbadge;
            public string dtime;
            public string op;
            public string tag;
            public string targa;
            public string datada;
            public string dataa;
            public string km;
            public string status;
            public string status_c;
            public string parking_slot;
            public string fuel_quantity;
            public string color;
            public string model;
            public string idkd;
        }

        public WsBooking(WebProxy proxy)
        {
            m_proxy = proxy;
        }

        public string POSTTENFORCE(string url, string auth, string idkd, string date)
        {
            string pageName = url + "api.svc/ScriptParameterSets";
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            string xmlRequest = "<?xml version=\"1.0\" encoding=\"utf-8\"?> " +
                                " <entry xmlns:d=\"http://schemas.microsoft.com/ado/2007/08/dataservices\" " +
                                "     xmlns:m=\"http://schemas.microsoft.com/ado/2007/08/dataservices/metadata\" " +
                                "     xmlns=\"http://www.w3.org/2005/Atom\"> " +
                                "   <title type=\"text\"></title> " +
                                "   <updated>2010-02-27T21:36:47Z</updated> " +
                                "   <author> " +
                                "     <name /> " +
                                "   </author> " +
                                "   <category term=\"TenForce.Execution.Api2.Objects.ScriptParameterSet\" " +
                                " scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "   <link rel=\"http://schemas.microsoft.com/ado/2007/08/dataservices/related/Parameters\" " +
                                "       type=\"application/atom+xml;type=feed\" title=\"Parameters\" href=\"ScriptParameterSets(0)/Parameters\"> " +
                                "     <m:inline> " +
                                "       <feed> " +
                                "         <entry> " +
                                "           <title type=\"text\"></title> " +
                                "           <updated>2010-02-27T21:36:47Z</updated> " +
                                "           <author> " +
                                "             <name /> " +
                                "           </author> " +
                                "           <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "               scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "           <content type=\"application/xml\"> " +
                                "             <m:properties> " +
                                "               <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "               <d:Name>idkd</d:Name> " +
                                "               <d:Value>" + idkd + "</d:Value> " +
                                "             </m:properties> " +
                                "           </content> " +
                                "         </entry> " +
                                "          <entry> " +
                                "           <title type=\"text\"></title> " +
                                "           <updated>2010-02-27T21:36:47Z</updated> " +
                                "           <author> " +
                                "             <name /> " +
                                "           </author> " +
                                "           <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "               scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "           <content type=\"application/xml\"> " +
                                "             <m:properties> " +
                                "               <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "               <d:Name>date</d:Name> " +
                                "               <d:Value>" + date + "</d:Value> " +
                                "             </m:properties> " +
                                "           </content> " +
                                "         </entry> " +
                                "       </feed> " +
                                "     </m:inline> " +
                                "   </link> " +
                                "   <content type=\"application/xml\"> " +
                                "     <m:properties> " +
                                "       <d:Id>0</d:Id> " +
                                "     </m:properties> " +
                                "   </content> " +
                                " </entry> ";

            byte[] reqBytes = new UTF8Encoding().GetBytes(xmlRequest);

            req.Method = "POST";
            req.Timeout = 8000;
            req.AllowWriteStreamBuffering = false;
            req.Headers.Add("TenForce-Auth", auth);
            req.ContentType = "application/atom+xml";
            req.ContentLength = reqBytes.Length;

            try
            {
                using (Stream reqStream = req.GetRequestStream())
                {
                    reqStream.Write(reqBytes, 0, reqBytes.Length);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw ex;
            }

            string id = string.Empty;
            HttpResponse resp = (HttpResponse)req.GetResponse();

            XDocument xmlreponse = new XDocument();
            using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
            {
                TextReader tr = new StringReader(sr.ReadToEnd());
                xmlreponse = XDocument.Load(tr);

                IEnumerable<XElement> ele = xmlreponse.Descendants();
                XElement elem = ele.Where(p => p.Name.LocalName == "Id").FirstOrDefault();

                id = elem.Value;
            }

            resp.Close();

            return id;
        }

        public JBookingResult GETTENFORCE(string id, string url, string auth)
        {
            string pageName = url + "api.svc/ExecuteAdminScript?scriptId=603&scriptParameterSetId=" + id.ToString();
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            req.Method = "GET";
            req.Timeout = 8000;
            req.Headers.Add("TenForce-Auth", auth);

            HttpResponse resp = (HttpResponse)req.GetResponse();

            string respValue = null;

            XDocument xmlreponse = new XDocument();
            using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
            {
                TextReader tr = new StringReader(sr.ReadToEnd());
                xmlreponse = XDocument.Load(tr);

                respValue = xmlreponse.Root.Value;
            }

            resp.Close();

            if (String.IsNullOrEmpty(respValue) || respValue.Length < 6)
                return null;

            return JsonDeserializer.Deserialize<JBookingResult>(new JsonReader(respValue.Substring(0, respValue.Length - 6)));
        }
    }
}
