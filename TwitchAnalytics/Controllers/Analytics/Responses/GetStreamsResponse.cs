using System.Collections.Generic;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TwitchAnalytics.API
{
    /// <summary>
    /// Response body for <see cref="AnalyticsController.GetStreamsAsync"/>.
    /// </summary>
    internal class GetStreamsResponse
    {
        #region Nested struct & class: StreamItem

        /// <summary>
        /// Struct for a stream item.
        /// </summary>
        internal struct StreamItem
        {
            /// <summary>User name.</summary>
            [JsonProperty(GetStreamsResponse.USER_NAME)]
            internal string UserName { get; }

            /// <summary>Title.</summary>
            [JsonProperty(GetStreamsResponse.TITLE)]
            internal string Title { get; }

            /// <summary>
            /// Struct constructor.
            /// </summary>
            internal StreamItem(string userName, string title)
            {
                this.UserName = userName;
                this.Title = title;
            }
        }

        #endregion

        #region Static & constant fields

        private const string USER_NAME = "user_name";
        private const string TITLE = "title";

        #endregion

        #region Autoproperties

        /// <summary>Streams.</summary>
        internal List<GetStreamsResponse.StreamItem> Streams { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Class constructor.
        /// </summary>
        internal GetStreamsResponse(JArray jArray)
        {
            this.Streams = new List<GetStreamsResponse.StreamItem>();
            for (int i = 0; i < jArray.Count; i++)
            {
                this.Streams.Add(new GetStreamsResponse.StreamItem(
                    (string)jArray[i][GetStreamsResponse.USER_NAME],
                    (string)jArray[i][GetStreamsResponse.TITLE]));
            }
        }

        #endregion
    }
}