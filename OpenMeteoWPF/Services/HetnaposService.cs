using OpenMeteoWPF.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace OpenMeteoWPF.Services
{
    internal class HetnaposService
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<Hetnapos> GetHetnapos(string url)
        {
            Hetnapos data = await client.GetFromJsonAsync<Hetnapos>(url);
            return data;
        }
    }
}