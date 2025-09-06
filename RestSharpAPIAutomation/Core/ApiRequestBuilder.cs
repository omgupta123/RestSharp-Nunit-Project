using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestSharpAPIAutomation.Core
{
    public static class ApiRequestBuilder
    {
        public static RestRequest BuildRequest(string endpoint, Method method, object body = null)
        {
            var request = new RestRequest(endpoint, method);
            if (body != null)
            {
                request.AddJsonBody(body);
            }
            return request;
        }
    }

}
