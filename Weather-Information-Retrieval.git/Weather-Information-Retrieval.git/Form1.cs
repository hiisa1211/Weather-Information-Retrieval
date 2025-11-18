using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Weather_Information_Retrieval.git
{
    using System;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        private WeatherService weatherService = new WeatherService();
        private WeatherHistoryManager historyManager = new WeatherHistoryManager();

        public Form1()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void btnGetWeather_Click(object sender, EventArgs e)
        {
            string city = txtCityName.Text.Trim();
            if (string.IsNullOrEmpty(city)) return;

            try
            {
                var info = weatherService.GetWeather(city);
                lblResult.Text = $"{info.CityName}：{info.Temperature}℃（{info.Description}）";
                picIcon.Image = WeatherIconHelper.GetWeatherIcon(info.IconCode);

                string entry = $"{DateTime.Now:yyyy/MM/dd HH:mm} - {info.CityName} - {info.Temperature}℃ - {info.Description}";
                historyManager.SaveHistory(entry);
                lstHistory.Items.Add(entry);
            }
            catch (Exception ex)
            {
                MessageBox.Show("エラー：" + ex.Message);
            }
        }

        private void LoadHistory()
        {
            var history = historyManager.LoadHistory();
            lstHistory.Items.AddRange(history.ToArray());
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            historyManager.ClearHistory();
            lstHistory.Items.Clear();
        }
    }
}
