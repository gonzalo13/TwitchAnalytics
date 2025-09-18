using Newtonsoft.Json;

namespace TwitchAnalytics.API
{
    /// <summary>
    /// Standardized error response returned when a request fails.
    /// </summary>
    internal class ErrorResponse
    {
        #region Static & constant fields

        private const string ERROR = "error";

        #endregion

        #region Autoproperties

        /// <summary>Error message.</summary>
        [JsonProperty(ErrorResponse.ERROR)]
        internal string Message { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Class constructor.
        /// </summary>
        internal ErrorResponse(string message)
        {
            this.Message = message;
        }

        #endregion
    }
}