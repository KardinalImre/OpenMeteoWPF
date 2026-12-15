using OpenMeteoWPF.Model;
using OpenMeteoWPF.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OpenMeteoWPF
{
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;
        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=48.0403&longitude=20.9025&hourly=temperature_2m,precipitation&timezone=auto";

        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetHetnapos(hetnaposurl);

            if (hetnapos != null)
            {
                List<string> napok = new List<string>();
                List<string> orak = new List<string>();

                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split("T")[0]);
                    orak.Add(d.Split("T")[1]);
                }

                nap.ItemsSource = napok.Distinct().ToList();
                ora.ItemsSource = orak.Distinct().ToList();

                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();
            }
        }

        private void GetHo()
        {
            if (hetnapos != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >= 0)
            {
                int index = ora.SelectedIndex + (nap.SelectedIndex * 24);
                fok.Content = hetnapos.hourly.temperature_2m[index] + " °C";
            }
            var napiHo = hetnapos.hourly.temperature_2m.Skip(nap.SelectedIndex * 24).Take(24).ToList();
            var napiEso = hetnapos.hourly.precipitation.Skip(nap.SelectedIndex * 24).Take(24).ToList();

            double max = napiHo.Max();
            double min = napiHo.Min();
            int maxOra = napiHo.IndexOf(max);
            int minOra = napiHo.IndexOf(min);
            double osszEso = napiEso.Sum();
            int esosOrak = napiEso.Count(e => e > 0);

            osszefoglalo.Text =
                $"Napi összefoglaló ({nap.SelectedItem})\n\n" +
                $"Legmelegebb: {max} °C ({maxOra}:00)\n" +
                $"Leghidegebb: {min} °C ({minOra}:00)\n" +
                $"Csapadék: {osszEso:0.0} mm, {esosOrak} órán át esik";
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }
    }
}