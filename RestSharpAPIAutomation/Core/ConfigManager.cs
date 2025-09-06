using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;


namespace RestSharpAPIAutomation.Core
{
    public static class ConfigManager
    {
        private static readonly string configPath = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
            "Config",
            "AppSettings.json"
        );

        private static readonly JObject config = JObject.Parse(File.ReadAllText(configPath));

        public static string GetBaseUrl() => config["BaseUrl"].ToString();

        public static Dictionary<string, string> GetDefaultHeaders()
        {
            return config["DefaultHeaders"].ToObject<Dictionary<string, string>>();
        }
    }
}