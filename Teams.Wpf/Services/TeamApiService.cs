using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Teams.Desktop.Services
{
    public class TeamApiService
    {
        private const string BaseUrl = "https://localhost:5259/";
        private readonly HttpClient _httpClient;

        public TeamApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress= new Uri(BaseUrl);
        }
    }
}
