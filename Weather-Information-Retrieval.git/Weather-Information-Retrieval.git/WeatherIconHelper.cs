using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather_Information_Retrieval.git
{
    using System.Drawing;
    using System.Net;

    public static class WeatherIconHelper
    {
        public static Image GetWeatherIcon(string iconCode)
        {
            string url = $"https://openweathermap.org/img/wn/{iconCode}@2x.png";
            using (WebClient client = new WebClient())
            {
                byte[] data = client.DownloadData(url);
                using (var ms = new System.IO.MemoryStream(data))
                {
                    return Image.FromStream(ms);
                }
            }
        }
    }
}
