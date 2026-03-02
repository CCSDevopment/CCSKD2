using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Xml.Linq;
using CodeBetter.Json;
using log4net;
using Rebex.Net;

namespace tmsitalia.ccs.webcall
{
    public class WsPickup
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(WsPickup));

        private WebProxy m_proxy;

        public WsPickup(WebProxy proxy)
        {
            m_proxy = proxy;
        }

        public string POSTTENFORCE(string url, string auth, string pnr, string tag, string date, string doorclosed)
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
                                "               <d:Name>pnr</d:Name> " +
                                "               <d:Value>" + pnr + "</d:Value> " +
                                "             </m:properties> " +
                                "           </content> " +
                                "         </entry> " +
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
                                "               <d:Name>tag_rfid</d:Name> " +
                                "               <d:Value>" + tag + "</d:Value> " +
                                "             </m:properties> " +
                                "           </content> " +
                                "         </entry> " +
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
                                "               <d:Name>data</d:Name> " +
                                "               <d:Value>" + date + "</d:Value> " +
                                "             </m:properties> " +
                                "           </content> " +
                                "         </entry> " +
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
                                "               <d:Name>doorclosed</d:Name> " +
                                "               <d:Value>" + doorclosed + "</d:Value> " +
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

        public Result GETTENFORCE(string id, string url, string auth)
        {
            Result res = new Result();
            string pageName = url + "api.svc/ExecuteAdminScript?scriptId=601&scriptParameterSetId=" + id.ToString();
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            req.Method = "GET";
            req.Timeout = 8000;
            req.Headers.Add("TenForce-Auth", auth);

            HttpResponse resp = (HttpResponse)req.GetResponse();
            string respValue = String.Empty;
            try
            {
                XDocument xmlreponse = new XDocument();
                using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
                {
                    TextReader tr = new StringReader(sr.ReadToEnd());
                    xmlreponse = XDocument.Load(tr);

                    respValue = xmlreponse.Root.Value;
                    res = JsonDeserializer.Deserialize<Result>(new JsonReader(respValue.Substring(0, respValue.Length - 6)));
                }
            }
            catch (Exception e)
            {
                throw new Exception(respValue, e);
            }

            resp.Close();

            return res;
        }
    }
}
