using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestSharpAPIAutomation
{
    public static class Logger
    {
        public static void LogResponse(RestResponse response)
        {
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Content: {response.Content}");
        }
    }

}
