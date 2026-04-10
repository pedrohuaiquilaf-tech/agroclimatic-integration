using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Security.Cryptography;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class General
    {
        public static DateTime validaFechaTiempo(DateTime fecTiempo)
        {
            DateTime auxFechaTiempo;
            int minuto = 0;
            /*Si min = 0 a 14 => min = 0
            Si min = 15 a 29 => min = 15
            Si min = 30 a 44 => min = 30
            Si min = 45 a 59 => min = 45
             */
            if (fecTiempo.Minute >= 0 && fecTiempo.Minute <= 14)
            {
                minuto = 0;
            }
            else if (fecTiempo.Minute >= 15 && fecTiempo.Minute <= 29)
            {
                minuto = 15;
            }
            else if (fecTiempo.Minute >= 30 && fecTiempo.Minute <= 44)
            {
                minuto = 30;
            }
            else if (fecTiempo.Minute >= 45 && fecTiempo.Minute <= 59)
            {
                minuto = 45;
            }
            auxFechaTiempo = new DateTime(fecTiempo.Year, fecTiempo.Month, fecTiempo.Day, fecTiempo.Hour, minuto, 0);
            return auxFechaTiempo;
        }
        public static string ComputeHashHMACSHA256(string hashedPassword, string message)
        {
            var key = Encoding.UTF8.GetBytes(hashedPassword);
            string hashString;

            using (var hmac = new HMACSHA256(key))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
                hashString = ToHex(hash, false);
            }

            return hashString;
        }
        public static string ToHex(byte[] bytes, bool upperCase)
        {
            StringBuilder result = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
                result.Append(bytes[i].ToString(upperCase ? "X2" : "x2"));
            return result.ToString();
        }
        public static double convertirFechaToTSUnix(DateTime fecha, bool aplicarParGMT)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            int gmt = aplicarParGMT ? int.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("GMT")) : 0;

            return (fecha.AddHours(gmt).ToUniversalTime() - epoch).TotalSeconds;
        }
        public static DateTime convertirTSUnixToFecha(double ts, bool aplicarParGMT)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            int gmt = aplicarParGMT ? int.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("GMT")) : 0;

            DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            long unixTimeStampInTicks = (long)(ts * TimeSpan.TicksPerSecond);
            return new DateTime(epoch.Ticks + unixTimeStampInTicks, System.DateTimeKind.Utc).AddHours(gmt);
        }
    }
}
