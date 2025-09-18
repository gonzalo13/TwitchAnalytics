using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Newtonsoft.Json.Linq;

namespace TwitchAnalytics.API
{
    /// <summary>
    /// Analytics API calls.
    /// </summary>
    [Route("analytics")]
    public class AnalyticsController : Controller
    {
        #region Static & constant fields

        private const string ID = "id";

        #endregion

        #region Constructors

        /// <summary>
        /// Controller constructor.
        /// </summary>
        public AnalyticsController() { }

        #endregion

        #region Methods: GET

        /// <summary>
        /// Returns the information for the given streamer id.
        /// </summary>
        [HttpGet("user")]
        public async Task<IActionResult> GetStreamerAsync([FromQuery(Name = AnalyticsController.ID)] long id)
        {
            if (id <= 0)
                return BadRequest(new ErrorResponse("Invalid or missing 'id' parameter."));

            return await this.DoIfTokenIsValidAsync(async () =>
            {
                JArray jArray = await TwitchAPI.GetStreamerAsync(id);
                return jArray.Count > 0 ? (IActionResult)this.Ok(new GetStreamerResponse((JObject)jArray[0])) : this.NotFound(new ErrorResponse("User not found."));
            });
        }

        /// <summary>
        /// Returns the information for current live streams.
        /// </summary>
        [HttpGet("streams")]
        public async Task<IActionResult> GetStreamsAsync() =>
            await this.DoIfTokenIsValidAsync(async () =>
            {
                return Ok(new GetStreamsResponse(await TwitchAPI.GetStreamsAsync()).Streams);
            });

        #endregion

        #region Private methods

        /// <summary>
        /// Checks if the current token is valid, and if so, executes the func.
        /// </summary>
        private async Task<IActionResult> DoIfTokenIsValidAsync(Func<Task<IActionResult>> func)
        {
            try
            {
                await TwitchAPI.ValidateAccessTokenAsync();
            }
            catch (UnauthorizedAccessException)
            {
                try
                {
                    // Tries to refresh the token if it throws an unauthorized exception.
                    await TwitchAPI.GetAccessTokenAsync();
                }
                catch (Exception)
                {
                    return this.StatusCode(401, new ErrorResponse("Unauthorized. Twitch access token is invalid or has expired."));
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new ErrorResponse("Internal server error."));
            }

            // Token is valid, run func.
            try
            {
                return await func();
            }
            catch (Exception)
            {
                return StatusCode(500, new ErrorResponse("Internal server error."));
            }
        }

        #endregion
    }
}