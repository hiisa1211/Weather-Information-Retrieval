using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//追加
using System.Net.Http;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;

namespace Weather_Information_Retrieval.git
{
    

    public class WeatherService
    {
        private readonly string apiKey = "YOUR_API_KEY"; // OpenWeatherMapのAPIキー

        public WeatherInfo GetWeather(string city)
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric&lang=ja";

            using (HttpClient client = new HttpClient())
            {
                var response = client.GetStringAsync(url).Result;
                JObject json = JObject.Parse(response);

                return new WeatherInfo
                {
                    CityName = json["name"].ToString(),
                    Temperature = (double)json["main"]["temp"],
                    Description = json["weather"][0]["description"].ToString(),
                    IconCode = json["weather"][0]["icon"].ToString()
                };
            }
        }
    }
}
