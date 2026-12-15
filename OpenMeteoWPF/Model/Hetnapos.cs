using System;
using System.Collections.Generic;
using System.Text;

namespace OpenMeteoWPF.Model
{
    public class Hetnapos
    {
        public Hourly hourly { get; set; }

        public Hetnapos(Hourly hourly)
        {
            this.hourly = hourly;
        }
    }

    public class Hourly
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
        public List<double> precipitation { get; set; }
    }
}