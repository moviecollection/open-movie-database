using System.Net;

namespace MovieCollection.OpenMovieDatabase.Models
{
    public class HttpResponse<T>
    {
        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        public T? Response { get; set; }

        /// <summary>
        /// Gets a value that indicates if the HTTP response was successful.
        /// </summary>
        public bool IsSuccessStatusCode { get; set; }

        /// <summary>
        /// Gets or sets the status code of the HTTP response.
        /// </summary>
        public HttpStatusCode StatusCode { get; set; }
    }
}
