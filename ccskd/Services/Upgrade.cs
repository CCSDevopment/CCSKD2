using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Diagnostics;
using log4net;
using tmsitalia.ccskd.it.ccsitalia;

namespace tmsitalia.ccskd.services
{
    public class Upgrade
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Upgrade));

        public delegate void BeforeDownloadHandler(object sender, UpgradeFileArgs args);
        public delegate void AfterDownloadHandler(object sender, UpgradeFileArgs args);
        public delegate bool WhileDownloadHandler(object sender, UpgradeFileArgs args);

        public event BeforeDownloadHandler BeforeDownload;
        public event AfterDownloadHandler AfterDownload;
        public event WhileDownloadHandler WhileDownload;

        public readonly int BUF_LENGHT = 16384 * 4;

        private kdMaintenance m_kdm;

        public Upgrade(kdMaintenance kdm, string folder)
        {
            m_kdm = kdm;
            m_folder = folder;
        }

        public Upgrade(kdMaintenance kdm, string folder, string url, int timeout)
            : this(kdm, folder)
        {
            Url = url;
            Timeout = timeout;
        }

        string m_folder;
        public string Folder
        {
            get { return m_folder; }
            set { m_folder = value; }
        }

        public string Url
        {
            get { return m_kdm.Url; }
            set { m_kdm.Url = value; }
        }

        public int Timeout
        {
            get { return m_kdm.Timeout; }
            set { m_kdm.Timeout = value; }
        }

        public DownloadInfo GetDownloadInfo(string deviceId, string clientName, string appName, int majorVersion, int minorVersion, int revision)
        {
            return m_kdm.PrepareDownload(clientName, appName, deviceId, majorVersion, minorVersion);
        }

        public bool Download(DownloadInfo dInfo)
        {
            bool result = true;

            if (BeforeDownload != null)
                BeforeDownload(this, new UpgradeFileArgs(0, dInfo));

            string pathname = Path.Combine(Folder, dInfo.Md5);
            using (BinaryWriter binWriter = File.Exists(pathname) ?
                new BinaryWriter(File.Open(pathname, FileMode.Append)) : 
                new BinaryWriter(File.Create(pathname)))
            {
                DownloadData dData = new DownloadData();
                for (int i = 0; binWriter.BaseStream.Length < dInfo.Size; i++)
                {
                    dData = m_kdm.ReadBinaryData(dInfo.AppName, dInfo.FileName, dInfo.Md5, Convert.ToInt32(binWriter.BaseStream.Length), BUF_LENGHT);
                    binWriter.Write(dData.Data);
                    if (WhileDownload != null)
                    {
                        if (!WhileDownload(this, new UpgradeFileArgs(0, dInfo, binWriter.BaseStream.Length)))
                        {
                            result = false;
                            break;
                        }
                    }
                }
            }

            if (AfterDownload != null)
                AfterDownload(this, new UpgradeFileArgs(0, dInfo));

            // Restore original filename
            if (result)
            {
                string originalName = Path.Combine(Folder, dInfo.FileName);
                File.Delete(originalName);
                File.Move(pathname, originalName);
            }

            return result;
        }
    }

    public class UpgradeFileArgs : EventArgs
    {
        public UpgradeFileArgs(int index, DownloadInfo info)
        {
            Index = index;
            Info = info;
        }

        public UpgradeFileArgs(int index, DownloadInfo info, long offset)
            : this(index, info)
        {
            Offset = offset;
        }

        public int Index;
        public DownloadInfo Info;
        public long Offset;
    }
}
