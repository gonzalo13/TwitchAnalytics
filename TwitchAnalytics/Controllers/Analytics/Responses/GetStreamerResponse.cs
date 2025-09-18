using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TwitchAnalytics.API
{
    /// <summary>
    /// Response body for <see cref="AnalyticsController.GetStreamerAsync(long)"/>.
    /// </summary>
    internal class GetStreamerResponse
    {
        #region Static & constant fields

        private const string ID = "id";
        private const string LOGIN = "login";
        private const string DISPLAY_NAME = "display_name";
        private const string TYPE = "type";
        private const string BROADCASTER_TYPE = "broadcaster_type";
        private const string DESCRIPTION = "description";
        private const string PROFILE_IMAGE_URL = "profile_image_url";
        private const string OFFLINE_IMAGE_URL = "offline_image_url";
        private const string VIEW_COUNT = "view_count";
        private const string CREATED_AT = "created_at";

        #endregion

        #region Autoproperties

        /// <summary>Id.</summary>
        [JsonProperty(GetStreamerResponse.ID)]
        internal string Id { get; }

        /// <summary>Login.</summary>
        [JsonProperty(GetStreamerResponse.LOGIN)]
        internal string Login { get; }

        /// <summary>Display name.</summary>
        [JsonProperty(GetStreamerResponse.DISPLAY_NAME)]
        internal string DisplayName { get; }

        /// <summary>Type.</summary>
        [JsonProperty(GetStreamerResponse.TYPE)]
        internal string Type { get; }

        /// <summary>Broadcaster type.</summary>
        [JsonProperty(GetStreamerResponse.BROADCASTER_TYPE)]
        internal string BroadcasterType { get; }

        /// <summary>Description.</summary>
        [JsonProperty(GetStreamerResponse.DESCRIPTION)]
        internal string Description { get; }

        /// <summary>Profile image url.</summary>
        [JsonProperty(GetStreamerResponse.PROFILE_IMAGE_URL)]
        internal string ProfileImageUrl { get; }

        /// <summary>Offline image url.</summary>
        [JsonProperty(GetStreamerResponse.OFFLINE_IMAGE_URL)]
        internal string OfflineImageUrl { get; }

        /// <summary>View count.</summary>
        [JsonProperty(GetStreamerResponse.VIEW_COUNT)]
        internal int ViewCount { get; }

        /// <summary>Created at.</summary>
        [JsonProperty(GetStreamerResponse.CREATED_AT)]
        internal string CreatedAt { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Class constructor.
        /// </summary>
        internal GetStreamerResponse(JObject jObject)
        {
            this.Id = (string)jObject[GetStreamerResponse.ID];
            this.Login = (string)jObject[GetStreamerResponse.LOGIN];
            this.DisplayName = (string)jObject[GetStreamerResponse.DISPLAY_NAME];
            this.Type = (string)jObject[GetStreamerResponse.TYPE];
            this.BroadcasterType = (string)jObject[GetStreamerResponse.BROADCASTER_TYPE];
            this.Description = (string)jObject[GetStreamerResponse.DESCRIPTION];
            this.ProfileImageUrl = (string)jObject[GetStreamerResponse.PROFILE_IMAGE_URL];
            this.OfflineImageUrl = (string)jObject[GetStreamerResponse.OFFLINE_IMAGE_URL];
            this.ViewCount = (int)jObject[GetStreamerResponse.VIEW_COUNT];
            this.CreatedAt = (string)jObject[GetStreamerResponse.CREATED_AT];
        }

        #endregion
    }
}