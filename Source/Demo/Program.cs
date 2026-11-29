using System;
using System.Net.Http;
using System.Threading.Tasks;
using MovieCollection.OpenMovieDatabase;
using MovieCollection.OpenMovieDatabase.Models;

namespace Demo
{
    internal class Program
    {
        // HttpClient is intended to be instantiated once per application, rather than per-use.
        // See: https://docs.microsoft.com/en-us/dotnet/api/system.net.http.httpclient
        private static readonly HttpClient _httpClient = new HttpClient();

        private static OpenMovieDatabaseOptions _options;
        private static OpenMovieDatabaseService _service;

        private static async Task Main()
        {
            _options = new OpenMovieDatabaseOptions("your-api-key-here");
            _service = new OpenMovieDatabaseService(_httpClient, _options);

            await InitializeMenu();
        }

        private static async Task InitializeMenu()
        {
Start:
            Console.Clear();
            Console.WriteLine("Welcome to the 'Open Movie Database' demo.\n");

            Console.WriteLine("1. Search Single Movie");
            Console.WriteLine("2. Search Movies");
            Console.WriteLine("3. Search Season");
            Console.WriteLine("4. Search Episode");

            Console.Write("\nPlease select an option: ");
            int input = Convert.ToInt32(Console.ReadLine());

            Console.Clear();

            var task = input switch
            {
                1 => GetSingleMovieAsync(),
                2 => GetMoviesAsync(),
                3 => GetSeasonAsync(),
                4 => GetEpisodeAsync(),
                _ => null,
            };

            if (task != null)
            {
                await task;
            }

            Console.WriteLine("\nPress any key to go back to the menu...");
            Console.ReadKey();

            goto Start;
        }

        private static async Task GetSingleMovieAsync()
        {
            var search = new NewMovieSearch
            {
                Query = "Iron Man",
            };

            var result = await _service.SearchMovieAsync(search);

            if (result.Response is null || !result.Response.IsSuccess)
            {
                Console.WriteLine($"IsSuccess: {result.Response?.IsSuccess}");
                Console.WriteLine($"Error: {result.Response?.Error}");
                return;
            }

            Print(result.Response);
        }

        private static async Task GetMoviesAsync()
        {
            var search = new NewMoviesSearch
            {
                Query = "three colors",
            };

            var result = await _service.SearchMoviesAsync(search);

            if (result.Response is null || !result.Response.IsSuccess)
            {
                Console.WriteLine($"IsSuccess: {result.Response?.IsSuccess}");
                Console.WriteLine($"Error: {result.Response?.Error}");
                return;
            }

            foreach (var item in result.Response.Items)
            {
                Print(item);
            }
        }

        private static async Task GetSeasonAsync()
        {
            var result = await _service.SearchSeasonAsync("tt5687612", 1);

            if (result.Response is null || !result.Response.IsSuccess)
            {
                Console.WriteLine($"IsSuccess: {result.Response?.IsSuccess}");
                Console.WriteLine($"Error: {result.Response?.Error}");
                return;
            }

            Print(result.Response);

            Console.WriteLine("Episodes:");

            foreach (var item in result.Response.Episodes)
            {
                Print(item);
            }

            Console.WriteLine();
        }

        private static async Task GetEpisodeAsync()
        {
            var result = await _service.SearchEpisodeAsync("tt0262150", 2, 1);

            if (result.Response is null || !result.Response.IsSuccess)
            {
                Console.WriteLine($"IsSuccess: {result.Response?.IsSuccess}");
                Console.WriteLine($"Error: {result.Response?.Error}");
                return;
            }

            Print(result.Response);
        }

        private static void Print(Movie item)
        {
            Console.WriteLine($"Title: {item.Title}");
            Console.WriteLine($"Year: {item.Year}");
            Console.WriteLine($"Type: {item.Type}");
            Console.WriteLine($"ImdbId: {item.ImdbId}");
            Console.WriteLine($"ImdbRating: {item.ImdbRating}");
            Console.WriteLine($"ImdbVotes: {item.ImdbVotes}");
            Console.WriteLine($"Metascore: {item.Metascore}");

            if (!string.IsNullOrEmpty(item.Season))
            {
                Console.WriteLine($"Season: {item.Season}");
            }

            Console.WriteLine();
        }

        private static void Print(SearchItem item)
        {
            Console.WriteLine($"Title: {item.Title}");
            Console.WriteLine($"Year: {item.Year}");
            Console.WriteLine($"Type: {item.Type}");
            Console.WriteLine($"ImdbId: {item.ImdbId}");
            Console.WriteLine();
        }

        private static void Print(Season item)
        {
            Console.WriteLine($"Title: {item.Title}");
            Console.WriteLine($"SeasonNumber: {item.SeasonNumber}");
            Console.WriteLine($"TotalSeasons: {item.TotalSeasons}");
            Console.WriteLine();
        }

        private static void Print(Episode item)
        {
            Console.WriteLine($"Title: {item.Title}");
            Console.WriteLine($"Released: {item.Released}");
            Console.WriteLine($"EpisodeNumber: {item.EpisodeNumber}");
            Console.WriteLine($"ImdbId: {item.ImdbId}");
            Console.WriteLine($"ImdbRating: {item.ImdbRating}");
            Console.WriteLine();
        }
    }
}
