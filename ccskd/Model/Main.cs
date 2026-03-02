using System;
using System.Collections.Generic;
using System.Text;
using emate.efc.mvc;
using log4net;
using tmsitalia.ccskd.BusinessLayer;
using System.Net;

namespace tmsitalia.ccskd.Model
{
    public class Main : Command
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Main));

        public override void execute(Dictionary<string, PropertyType> prop)
        {
            Engine engine = new Engine(App.AppContext, PM.Url, PM.Auth, PM.ProxyUrl, PM.ProxyUser, PM.ProxyPwd, 
                PM.PollingTimeout, PM.PingTimeout, PM.AlertOfflineThreshold, PM.RebootOfflineThreshold);
            engine.Run();
            this.Context.AppExitSignal = true;
        }
    }
}
