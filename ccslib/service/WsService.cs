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
using System.Net.Sockets;

namespace tmsitalia.ccs.webcall
{
    public class Result
    {
        public Result() { }

        public int code;
        public string data;
    }

    public class WsService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(WsService));

        private WebProxy m_proxy;

        public WsService(WebProxy proxy)
        {
            this.m_proxy = proxy;
        }

        public Result GetServerTime(string url, string auth)
        {
            string pageName = url + "api.svc/ExecuteAdminScript?scriptId=606&scriptParameterSetId=0";
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            req.Method = "GET";
            req.Timeout = 5000;
            req.Headers.Add("TenForce-Auth", auth);

            HttpResponse resp = null;
            try
            {
                resp = (HttpResponse)req.GetResponse();
                string returnValue = null;

                XDocument xmlreponse = new XDocument();
                using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
                {
                    TextReader tr = new StringReader(sr.ReadToEnd());
                    xmlreponse = XDocument.Load(tr);
                    returnValue = xmlreponse.Root.Value;
                }

                if (string.IsNullOrEmpty(returnValue) || returnValue.Length < 6)
                    throw new ApplicationException("GetServerTime: invalid response payload");

                return JsonDeserializer.Deserialize<Result>(new JsonReader(returnValue.Substring(0, returnValue.Length - 6)));
            }
            catch (Exception e)
            {
                if (IsConnectivityFailure(e))
                    log.Warn("GetServerTime failed (connectivity): " + e.Message);
                else
                    log.Warn("GetServerTime failed", e);
                throw;
            }
            finally
            {
                if (resp != null)
                    resp.Close();
            }
        }

        public Result Anomalies(string url, string auth, string tag, string pnr, string date, string idkd, string anomaly)
        {
            string id = POSTTENFORCEANOMALIES(url, auth, tag, pnr, date, idkd, anomaly);
            return GETTENFORCEANOMALIES(id, url, auth);
        }

        private string POSTTENFORCEANOMALIES(string url, string auth, string tag, string pnr, string date, string idkd, string anomaly)
        {
            string pageName = url + "api.svc/ScriptParameterSets";
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            string xmlRequest = "<?xml version=\"1.0\" encoding=\"utf-8\"?> " +
                                "<entry xmlns:d=\"http://schemas.microsoft.com/ado/2007/08/dataservices\" " +
                                "    xmlns:m=\"http://schemas.microsoft.com/ado/2007/08/dataservices/metadata\" " +
                                "    xmlns=\"http://www.w3.org/2005/Atom\"> " +
                                "  <title type=\"text\"></title> " +
                                "  <updated>2010-02-27T21:36:47Z</updated> " +
                                "  <author> " +
                                "    <name /> " +
                                "  </author> " +
                                "  <category term=\"TenForce.Execution.Api2.Objects.ScriptParameterSet\" " +
                                "scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "  <link rel=\"http://schemas.microsoft.com/ado/2007/08/dataservices/related/Parameters\" " +
                                "      type=\"application/atom+xml;type=feed\" title=\"Parameters\" href=\"ScriptParameterSets(0)/Parameters\"> " +
                                "    <m:inline> " +
                                "      <feed> " +
                                "        <entry> " +
                                "          <title type=\"text\"></title> " +
                                "          <updated>2010-02-27T21:36:47Z</updated> " +
                                "          <author> " +
                                "            <name /> " +
                                "          </author> " +
                                "          <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "              scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "          <content type=\"application/xml\"> " +
                                "            <m:properties> " +
                                "              <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "              <d:Name>tag_rfid</d:Name> " +
                                "              <d:Value>" + tag + "</d:Value> " +
                                "            </m:properties> " +
                                "          </content> " +
                                "        </entry> " +
                                "        <entry> " +
                                "          <title type=\"text\"></title> " +
                                "          <updated>2010-02-27T21:36:47Z</updated> " +
                                "          <author> " +
                                "            <name /> " +
                                "          </author> " +
                                "          <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "              scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "          <content type=\"application/xml\"> " +
                                "            <m:properties> " +
                                "              <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "              <d:Name>pnr</d:Name> " +
                                "              <d:Value>" + pnr + "</d:Value> " +
                                "            </m:properties> " +
                                "          </content> " +
                                "        </entry> " +
                                "        <entry> " +
                                "          <title type=\"text\"></title> " +
                                "          <updated>2010-02-27T21:36:47Z</updated> " +
                                "          <author> " +
                                "            <name /> " +
                                "          </author> " +
                                "          <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "              scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "          <content type=\"application/xml\"> " +
                                "            <m:properties> " +
                                "              <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "              <d:Name>date</d:Name> " +
                                "              <d:Value>" + date + "</d:Value> " +
                                "            </m:properties> " +
                                "          </content> " +
                                "        </entry> " +
                                "        <entry> " +
                                "          <title type=\"text\"></title> " +
                                "          <updated>2010-02-27T21:36:47Z</updated> " +
                                "          <author> " +
                                "            <name /> " +
                                "          </author> " +
                                "          <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "              scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "          <content type=\"application/xml\"> " +
                                "            <m:properties> " +
                                "              <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "              <d:Name>idkd</d:Name> " +
                                "              <d:Value>" + idkd + "</d:Value> " +
                                "            </m:properties> " +
                                "          </content> " +
                                "        </entry> " +
                                "        <entry> " +
                                "          <title type=\"text\"></title> " +
                                "          <updated>2010-02-27T21:36:47Z</updated> " +
                                "          <author> " +
                                "            <name /> " +
                                "          </author> " +
                                "          <category term=\"TenForce.Execution.Api2.Objects.ScriptParameter\" " +
                                "              scheme=\"http://schemas.microsoft.com/ado/2007/08/dataservices/scheme\" /> " +
                                "          <content type=\"application/xml\"> " +
                                "            <m:properties> " +
                                "              <d:Id m:type=\"Edm.Int32\">0</d:Id> " +
                                "              <d:Name>anomaly</d:Name> " +
                                "              <d:Value>" + anomaly + "</d:Value> " +
                                "            </m:properties> " +
                                "          </content> " +
                                "        </entry> " +
                                "      </feed> " +
                                "    </m:inline> " +
                                "  </link> " +
                                "  <content type=\"application/xml\"> " +
                                "    <m:properties> " +
                                "      <d:Id>0</d:Id> " +
                                "    </m:properties> " +
                                "  </content> " +
                                "</entry> ";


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

        private Result GETTENFORCEANOMALIES(string id, string url, string auth)
        {
            Result res = new Result();
            string pageName = url + "api.svc/ExecuteAdminScript?scriptId=604&scriptParameterSetId=" + id.ToString();
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            req.Method = "GET";
            req.Timeout = 8000;
            req.Headers.Add("TenForce-Auth", auth);

            HttpResponse resp = (HttpResponse)req.GetResponse();

            string Return = null;

            XDocument xmlreponse = new XDocument();
            using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
            {
                TextReader tr = new StringReader(sr.ReadToEnd());
                xmlreponse = XDocument.Load(tr);

                Return = xmlreponse.Root.Value;
            }
            try
            {
                res = JsonDeserializer.Deserialize<Result>(new JsonReader(Return.Substring(0, Return.Length - 6)));
            }
            catch (Exception e)
            {
                throw new Exception(Return, e);
            }

            resp.Close();

            return res;
        }

        public void Ping(string url, string auth)
        {
            string pageName = url + "api.svc/ExecuteAdminScript?scriptId=701&scriptParameterSetId=0";
            HttpRequest req = TlsHttpRequestFactory.Create(pageName, m_proxy);
            req.KeepAlive = true;

            req.Method = "GET";
            req.Timeout = 5000;
            req.Headers.Add("TenForce-Auth", auth);

            HttpResponse resp = null;
            try
            {
                resp = (HttpResponse)req.GetResponse();
            }
            catch (Exception ex)
            {
                if (IsConnectivityFailure(ex))
                    log.Warn("Ping failed (connectivity). Url: " + pageName + " Err: " + ex.Message);
                else
                    log.Warn("Ping failed. Url: " + pageName, ex);
                throw;
            }
            finally
            {
                if (resp != null)
                    resp.Close();
            }
        }

        private static bool IsConnectivityFailure(Exception ex)
        {
            Exception curr = ex;
            while (curr != null)
            {
                if (curr is WebException || curr is SocketException)
                    return true;

                if (!string.IsNullOrEmpty(curr.Message) &&
                    (curr.Message.IndexOf("ProxySocketException", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     curr.Message.IndexOf("WSACancelBlockingCall", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     curr.Message.IndexOf("Socket error 10004", StringComparison.OrdinalIgnoreCase) >= 0))
                    return true;

                curr = curr.InnerException;
            }

            return false;
        }
    }
}
