using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using tmsitalia.ccs.webcall;

namespace Test
{
    /// <summary>
    /// Summary description for UnitTest1
    /// </summary>
    [TestClass]
    public class ccslibTest
    {
        //string m_url = "http://terna.corporatecarsharing.biz/";
        string m_url = "https://posteitaliane.corporatecarsharing.biz/";
        string m_auth = "dGVuZm9yY2UuaXRAVEYuY29tfGRlbW9pdGFseTEyMTY4";
        //string m_proxyUrl = "http://proxypalm.servizi.prv:8080";
        string m_proxyUrl = "";
        string m_proxyUser = "SRV_CSS";
        string m_proxyPwd = "Terna.2015";

        WebProxy m_proxy;
        CCSInterface m_ccs;

        public ccslibTest()
        {
            if (m_proxyUrl != null)
            {
                m_proxy = new WebProxy();
                m_proxy.Address = new Uri(m_proxyUrl);
                m_proxy.Credentials = new NetworkCredential(m_proxyUser, m_proxyPwd);
            }

            m_ccs = new CCSInterface(m_url, m_auth, this.m_proxy);
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestServerTime()
        {
            try
            {
                DateTime dtime = m_ccs.GetServerTime();
            }
            catch
            {
            }
        }

        [TestMethod]
        public void TestPing()
        {
            m_ccs.Ping();
        }
    }
}
