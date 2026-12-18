using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using RevueCrafters.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace RevueCrafters.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class RevueTests
    {
        private RestClient client;

        private static string CreatedRevueId;

        

        private const string BaseUrl = "http://144.91.123.158:91";

        private const string Email = "Desi4778@softuni.com";

        private const string Password = "1234512345";

        private const string LoginEndpoint =
            "/api/User/Authentication";

       

        [OneTimeSetUp]
        public async Task Setup()
        {
            using var loginClient = new RestClient(BaseUrl);

            var loginRequest = new RestRequest(
                LoginEndpoint, Method.Post);

            loginRequest.AddJsonBody(new
            {
                email = Email,
                password = Password
            });

            var loginResponse =
                await loginClient.ExecuteAsync(loginRequest);

            Assert.That(loginResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Login failed: {loginResponse.Content}");

            Assert.That(loginResponse.Content,
                Is.Not.Null.And.Not.Empty);

            using var json = JsonDocument.Parse(
                loginResponse.Content);

            string token = json.RootElement
                .GetProperty("accessToken")
                .GetString();

            Assert.That(token,
                Is.Not.Null.And.Not.Empty);

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

        

        [Test, Order(1)]
        public async Task CreateRevue()
        {
            var request = new RestRequest(
                "/api/Revue/Create", Method.Post);

            request.AddJsonBody(new RevueDTO
            {
                Title = "New Revue",
                Description = "This is my new revue."
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("Successfully created!"));
        }

       

        [Test, Order(2)]
        public async Task GetAllRevues()
        {
            var request = new RestRequest(
                "/api/Revue/All", Method.Get);

            var response =
                await client.ExecuteAsync<List<RevueDTO>>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data, Is.Not.Empty);

            var lastCreatedRevue = response.Data
                .LastOrDefault(r => r.Title == "New Revue");

            Assert.That(lastCreatedRevue, Is.Not.Null,
                "The created revue was not found.");

            CreatedRevueId = lastCreatedRevue.Id;

            Assert.That(CreatedRevueId,
                Is.Not.Null.And.Not.Empty);
        }

       
        
        [Test, Order(3)]
        public async Task EditRevue()
        {
            Assert.That(CreatedRevueId,
                Is.Not.Null.And.Not.Empty);

            var request = new RestRequest(
                "/api/Revue/Edit", Method.Put);

            request.AddQueryParameter(
                "revueId", CreatedRevueId);

            request.AddJsonBody(new RevueDTO
            {
                Title = "Updated New Revue",
                Description = "Updated revue description."
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("Edited successfully"));
        }

       

        [Test, Order(4)]
        public async Task DeleteRevue()
        {
            Assert.That(CreatedRevueId,
                Is.Not.Null.And.Not.Empty);

            var request = new RestRequest(
                "/api/Revue/Delete", Method.Delete);

            request.AddQueryParameter(
                "revueId", CreatedRevueId);

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("The revue is deleted!"));

            CreatedRevueId = null;
        }

        

        [Test, Order(5)]
        public async Task CreateRevueWithoutRequiredFields()
        {
            var request = new RestRequest(
                "/api/Revue/Create", Method.Post);

            request.AddJsonBody(new
            {
                url = ""
            });

            var response =
                await client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

       

        [Test, Order(6)]
        public async Task EditNonExistingRevue()
        {
            string invalidId = "999999";

            var request = new RestRequest(
                "/api/Revue/Edit", Method.Put);

            request.AddQueryParameter("revueId", invalidId);

            request.AddJsonBody(new RevueDTO
            {
                Title = "Non Existing Revue",
                Description = "This revue does not exist."
            });

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound),
                $"Unexpected response: {response.Content}");

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("There is no such revue!"));
        }



        [Test, Order(7)]
        public async Task DeleteNonExistingRevue()
        {
            string invalidId = "999999";

            var request = new RestRequest(
                "/api/Revue/Delete", Method.Delete);

            request.AddQueryParameter("revueId", invalidId);

            var response =
                await client.ExecuteAsync<ApiResponseDTO>(request);


            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound),
                $"Unexpected response: {response.Content}");

            Assert.That(response.Data, Is.Not.Null);

            Assert.That(response.Data.Msg,
                Is.EqualTo("There is no such revue!"));
        }



        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}
