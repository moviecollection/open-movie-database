using Newtonsoft.Json;

namespace MovieCollection.OpenMovieDatabase.Models
{
    public class Response
    {
        /// <summary>
        /// Gets or sets a value indicating whether response was successful.
        /// </summary>
        [JsonProperty("Response")]
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        [JsonProperty("Error")]
        public string? Error { get; set; }
    }
}
