using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CodeBetter.Json;
using System.Globalization;
using log4net;
using System.Net;

namespace tmsitalia.ccs.webcall
{
    public enum FuelQuantity { EMPTY, RESERVE, ALMOST_EMPTY, HALF, ALMOST_FULL, FULL };
    public enum VehicleStatus { EMPTY, SUPER, DEFECTIVE, FAULT };
    public enum VehicleCleanness { EMPTY, CLEAN, DIRTY_IN, DIRTY_OUT, DIRTY };
    public enum AnomalyType { EMPTY, UNCLOSEDDOOR, WITHHELD };

    public class CCSInterface
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(CCSInterface));

        private String m_url;
        private String m_auth;
        private WebProxy m_proxy;

        public CCSInterface(String url, String auth, WebProxy proxy)
        {
            this.m_url = url;
            this.m_auth = auth;
            this.m_proxy = proxy;
        }

        public CCSInterface(String url, String auth, String proxyUrl, String proxyUser, String proxyPwd)
        {
            this.m_url = url;
            this.m_auth = auth;
            if (!String.IsNullOrEmpty(proxyUrl))
            {
                m_proxy = new WebProxy();
                m_proxy.Address = new Uri(proxyUrl);
                m_proxy.Credentials = new NetworkCredential(proxyUser, proxyPwd);
            }
        }

        public bool PickupCar(string pnr, string ifobId, DateTime dtime, bool doorClosed)
        {
            WsPickup service = new WsPickup(m_proxy);
            string date = DateAsStr(dtime);
            string id = service.POSTTENFORCE(m_url, m_auth, pnr, ifobId, date, doorClosed.ToString());
            Result res = service.GETTENFORCE(id, m_url, m_auth);
            return res.code >= 0;
        }

        public bool ReturnCar(string pnr, string ifobId, DateTime dtime, int km, FuelQuantity fuel, VehicleStatus vehicleStatus, VehicleCleanness vehicleCleanness, string slot, bool doorClosed)
        {
            WsReturn service = new WsReturn(m_proxy);
            string date = DateAsStr(dtime);
            string id = service.POSTTENFORCE(m_url, m_auth, pnr, ifobId, date, km.ToString(), fuel.ToString(), vehicleStatus.ToString(), vehicleCleanness.ToString(), slot, doorClosed.ToString());
            Result res = service.GETTENFORCE(id, m_url, m_auth);
            return res.code >= 0;
        }

        public List<Booking> GetBooking(string idkd, DateTime dtime)
        {
            WsBooking service = new WsBooking(m_proxy);
            List<Booking> result = new List<Booking>();
            string date = DateAsStr(dtime);
            string id = service.POSTTENFORCE(m_url, m_auth, idkd, date);
            WsBooking.JBookingResult res = service.GETTENFORCE(id, m_url, m_auth);

            if (res == null || res.retcode != 0)
            {
                log.Warn(res == null ? "GetBooking return null" : "GetBooking return " + res.retcode.ToString());
                return result;
            }

            foreach (WsBooking.JBooking jBooking in res.data.Booking)
            {
                try
                {
                    Booking booking = new Booking();

                    booking.Dtime = DateFromStr(jBooking.dtime);
                    booking.Pnr = jBooking.pnr;
                    booking.IdBadge = jBooking.idbadge;
                    booking.Operation = (Booking.OPERATION)Enum.Parse(typeof(Booking.OPERATION), jBooking.op, true);
                    booking.Ifob = jBooking.tag;
                    booking.Plate = jBooking.targa;
                    booking.DtFrom = DateFromStr(jBooking.datada);
                    booking.DtTo = DateFromStr(jBooking.dataa);
                    booking.IdKD = jBooking.idkd;
                    booking.Color = jBooking.color;
                    try
                    {
                        booking.FuelQuantity = (FuelQuantity)Enum.Parse(typeof(FuelQuantity), jBooking.fuel_quantity, true);
                    }
                    catch
                    {
                        booking.FuelQuantity = FuelQuantity.EMPTY;
                    }
                    try
                    {
                        booking.Km = int.Parse(jBooking.km);
                    }
                    catch
                    {
                        booking.Km = 0;
                    }
                    booking.Model = jBooking.model;
                    booking.ParkingSlot = jBooking.parking_slot;
                    try
                    {
                        booking.VehicleStatus = (VehicleStatus)Enum.Parse(typeof(VehicleStatus), jBooking.status, true);
                    }
                    catch
                    {
                        booking.VehicleStatus = VehicleStatus.EMPTY;
                    }
                    try
                    {
                        booking.VehicleCleanness = (VehicleCleanness)Enum.Parse(typeof(VehicleCleanness), jBooking.status_c, true);
                    }
                    catch
                    {
                        booking.VehicleCleanness = VehicleCleanness.EMPTY;
                    }

                    result.Add(booking);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }
            }

            return result;
        }

        public DateTime GetServerTime()
        {
            WsService service = new WsService(m_proxy);
            Result res = service.GetServerTime(m_url, m_auth);
            if (res == null)
                throw new ApplicationException("GetServerTime returned null result");
            if (res.code != 0)
                throw new ApplicationException("GetServerTime returned non-zero code: " + res.code.ToString());
            if (string.IsNullOrEmpty(res.data))
                throw new ApplicationException("GetServerTime returned empty payload");

            return DateFromStr(res.data);
        }

        public bool Anomalies(string ifobId, string pnr, DateTime dtime, string idkd, AnomalyType anomaly)
        {
            WsService service = new WsService(m_proxy);
            string date = DateAsStr(dtime);
            Result res = service.Anomalies(m_url, m_auth, ifobId, pnr, date, idkd, anomaly.ToString());
            return res.code >= 0;
        }

        public void Ping()
        {
            WsService service = new WsService(m_proxy);
            service.Ping(m_url, m_auth);
        }

        public bool SignalException(string idkd, DateTime dtime, string exception, string details)
        {
            WsSignalException service = new WsSignalException(m_proxy);
            string date = DateAsStr(dtime);
            string id = service.POSTTENFORCE(m_url, m_auth, idkd, date, exception, details);
            Result res = service.GETTENFORCE(id, m_url, m_auth);

            return res.code >= 0;
        }

        public static DateTime DateFromStr(String str)
        {
            return DateTime.ParseExact(str, "yyyy-MM-ddTHH:mm:ss.fffzzz", CultureInfo.InvariantCulture);
        }

        public static String DateAsStr(DateTime dtime)
        {
            return dtime.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz", CultureInfo.InvariantCulture);
        }
    }
}
