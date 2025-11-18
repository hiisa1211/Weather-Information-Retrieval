using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather_Information_Retrieval.git
{
    using System.Collections.Generic;
    using System.IO;

    public class WeatherHistoryManager
    {
        private readonly string filePath = "history.txt";

        public void SaveHistory(string entry)
        {
            File.AppendAllLines(filePath, new[] { entry });
        }

        public List<string> LoadHistory()
        {
            if (!File.Exists(filePath)) return new List<string>();
            return new List<string>(File.ReadAllLines(filePath));
        }

        public void ClearHistory()
        {
            if (File.Exists(filePath)) File.Delete(filePath);
        }
    }
}
