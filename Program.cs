using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace IssLocationTracker
{
    class Program
    {
        private static readonly HttpClient client = new HttpClient();
        private const string ApiUrl = "https://api.wheretheiss.at/v1/satellites/25544";

        static async Task Main(string[] args)
        {
            double secondsDelay = 1.0;

            // for customatiaon of update interval requirment part.

            Console.Write("Please enter update interval in seconds (minimum 0.5 and default 1): ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out double parsedInterval))
            {
                if (parsedInterval >= 0.5)
                {
                    secondsDelay = parsedInterval;
                }
                else
                {
                    Console.WriteLine("Interval is too low.");
                    secondsDelay = 0.5;
                }
            }
            else
            {
                Console.WriteLine("The input is invalid or empty. Please use default interval of 1 second.");
            }

            Console.WriteLine("\nTracking ISS Location...\n");

            // this one is a main tracking loop.

            while (true)
            {
                await FetchAndPrintIssLocationAsync();

                
                await Task.Delay((int)(secondsDelay * 1000));
            }
        }

        private static async Task FetchAndPrintIssLocationAsync()
        {
            try
            {
                
                HttpResponseMessage response = await client.GetAsync(ApiUrl);

                
                response.EnsureSuccessStatusCode();

                
                string jsonResponse = await response.Content.ReadAsStringAsync();

                
                IssLocation location = JsonSerializer.Deserialize<IssLocation>(jsonResponse);

                if (location != null)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ISS Position | Lat: {location.Latitude:F4} | Lng: {location.Longitude:F4} | Altitude: {location.Altitude:F2} km | Velocity: {location.Velocity:F2} km/h");
                }
            }
            catch (Exception)
            {
                // This last part is for imple error handling requirement.

                Console.WriteLine("Sorry, we couldnt fetch a file, please try again.");
            }
        }
    }
}