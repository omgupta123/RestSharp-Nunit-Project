using NUnit.Framework;
using RestSharp;
using RestSharpAPIAutomation.Core;
using RestSharpAPIAutomation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestSharpAPIAutomation.Tests
{
    [TestFixture]
    public class ApiTests
    {
        private ApiClient _client;
        
        [SetUp]
        public void Setup() => _client = new ApiClient();

        [Test]
        public async Task GetTest()
        {
            var request = ApiRequestBuilder.BuildRequest("/posts/1", Method.Get);
            var response = await _client.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

        }

        [Test]
        public async Task PostTest()
        {
            var payload = new SamplePayload { Title = "foo", Body = "bar", UserId = 1 };
            var request = ApiRequestBuilder.BuildRequest("/posts", Method.Post, payload);
            var response = await _client.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
        }

        [Test]
        public async Task PutTest()
        {
            var payload = new SamplePayload { Title = "updated", Body = "content", UserId = 1 };
            var request = ApiRequestBuilder.BuildRequest("/posts/1", Method.Put, payload);
            var response = await _client.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        }

        [Test]
        public async Task PatchTest()
        {
            var payload = new { Title = "patched title" };
            var request = ApiRequestBuilder.BuildRequest("/posts/1", Method.Patch, payload);
            var response = await _client.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
         }

        [Test]
        public async Task DeleteTest()
        {
            var request = ApiRequestBuilder.BuildRequest("/posts/1", Method.Delete);
            var response = await _client.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        }
    }

}
