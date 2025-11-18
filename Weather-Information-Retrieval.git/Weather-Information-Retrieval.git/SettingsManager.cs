using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather_Information_Retrieval.git
{
    public static string GetApiKey()
    {
        return ConfigurationManager.AppSettings["OpenWeatherMapApiKey"];
    }
}
