using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.WebUtilities;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace TwitchAnalytics.API
{
    /// <summary>
    /// Class to manage all API calls to Twitch.
    /// </summary> 
    public class TwitchAPI
    {
        #region Static & constant fields

        private static string AccessToken;

        private const string TOKEN_ENDPOINT = "https://id.twitch.tv/oauth2/token";
        private const string VALIDATE_ENDPOINT = "https://id.twitch.tv/oauth2/validate";
        private const string USERS_ENDPOINT = "https://api.twitch.tv/helix/users";
        private const string STREAMS_ENDPOINT = "https://api.twitch.tv/helix/streams";

        private const string OAUTH_AUTHORIZATION = "OAuth";
        private const string BEARER_AUTHORIZATION = "Bearer";

        private const string CLIENT_ID_HEADER = "Client-Id";

        private const string CLIENT_ID_KEY = "client_id";
        private const string CLIENT_SECRET_KEY = "client_secret";
        private const string GRANT_TYPE_KEY = "grant_type";
        private const string ACCESS_TOKEN_KEY = "access_token";
        private const string ID_KEY = "id";
        private const string DATA_KEY = "data";

        private const string CLIENT_ID_VALUE = "dlkwq9i2okmcofq0420dba20reo4uw";
        private const string CLIENT_SECRET_VALUE = "8c0ky0ee4nj92xj8fvk1bq0l8v46lp";
        private const string GRANT_TYPE_VALUE = "client_credentials";

        #endregion

        #region Static constructors

        /// <summary>
        /// Static class constructor.
        /// </summary>
        static TwitchAPI()
        {
            TwitchAPI.AccessToken = "k4axdslqy5j7e45niuttgfahpob70v";
        }

        #endregion

        #region Static methods

        /// <summary>
        /// Sends a request to Twitch API to validate the current access token.
        /// </summary>
        public static async Task ValidateAccessTokenAsync()
        {
            using (HttpClient httpClient = new HttpClient())
            {
                // Adds headers.
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(TwitchAPI.OAUTH_AUTHORIZATION, TwitchAPI.AccessToken);

                // Sends request.
                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(TwitchAPI.VALIDATE_ENDPOINT);

                await TwitchAPI.ReadContentAsync(httpResponseMessage);
            }
        }

        /// <summary>
        /// Sends a request to Twitch API to get a new access token.
        /// </summary>
        public static async Task GetAccessTokenAsync()
        {
            using (HttpClient httpClient = new HttpClient())
            {
                // Sends request.
                HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(
                    TwitchAPI.TOKEN_ENDPOINT,
                    new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        [TwitchAPI.CLIENT_ID_KEY] = TwitchAPI.CLIENT_ID_VALUE,
                        [TwitchAPI.CLIENT_SECRET_KEY] = TwitchAPI.CLIENT_SECRET_VALUE,
                        [TwitchAPI.GRANT_TYPE_KEY] = TwitchAPI.GRANT_TYPE_VALUE
                    }));

                JObject jObject = await TwitchAPI.ReadContentAsync(httpResponseMessage);

                // Updates access token.
                TwitchAPI.AccessToken = (string)jObject[TwitchAPI.ACCESS_TOKEN_KEY];
            }
        }

        /// <summary>
        /// Sends a request to Twitch API to get information for the given streamer id.
        /// </summary>
        public static async Task<JArray> GetStreamerAsync(long id)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                // Adds headers.
                httpClient.DefaultRequestHeaders.Add(TwitchAPI.CLIENT_ID_HEADER, TwitchAPI.CLIENT_ID_VALUE);
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(TwitchAPI.BEARER_AUTHORIZATION, TwitchAPI.AccessToken);

                // Sends request.
                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(QueryHelpers.AddQueryString(TwitchAPI.USERS_ENDPOINT, TwitchAPI.ID_KEY, id.ToString()));

                return (JArray)(await TwitchAPI.ReadContentAsync(httpResponseMessage))[TwitchAPI.DATA_KEY];
            }
        }

        /// <summary>
        /// Sends a request to Twitch API to get information for current live streams.
        /// </summary>
        public static async Task<JArray> GetStreamsAsync()
        {
            using (HttpClient httpClient = new HttpClient())
            {
                // Adds headers.
                httpClient.DefaultRequestHeaders.Add(TwitchAPI.CLIENT_ID_HEADER, TwitchAPI.CLIENT_ID_VALUE);
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(TwitchAPI.BEARER_AUTHORIZATION, TwitchAPI.AccessToken);

                // Sends request.
                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(TwitchAPI.STREAMS_ENDPOINT);

                return (JArray)(await TwitchAPI.ReadContentAsync(httpResponseMessage))[TwitchAPI.DATA_KEY];
            }
        }

        #endregion

        #region Private static methods

        /// <summary>
        /// Reads content from the given <see cref="HttpResponseMessage"/> and returns it as <see cref="JObject"/>.
        /// If it is not a success response, throws the suitable exception.
        /// </summary>
        private static async Task<JObject> ReadContentAsync(HttpResponseMessage httpResponseMessage)
        {
            string content = await httpResponseMessage.Content.ReadAsStringAsync();

            if (httpResponseMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException();
            else if (!httpResponseMessage.IsSuccessStatusCode)
                throw new Exception();

            return JObject.Parse(content);
        }

        #endregion
    }
}