using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestSharpAPIAutomation.Core
{
    public class ApiClient
    {
        public RestClient Client { get; }

        public ApiClient()
        {
            var options = new RestClientOptions(ConfigManager.GetBaseUrl());
            Client = new RestClient(options);

            foreach (var header in ConfigManager.GetDefaultHeaders())
            {
                Client.AddDefaultHeader(header.Key, header.Value);
            }
        }
    }
}