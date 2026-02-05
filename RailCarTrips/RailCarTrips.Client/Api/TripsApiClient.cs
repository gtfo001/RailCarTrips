using Microsoft.AspNetCore.Components.Forms;
using RailCarTrips.Shared.Dtos;
using System.Net.Http.Json;

namespace RailCarTrips.Client.Api
{
    public class TripsApiClient
    {
        private readonly HttpClient _http;

        public TripsApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task UploadEventsAsync(IBrowserFile file)
        {
            using var content = new MultipartFormDataContent();
            var stream = file.OpenReadStream(long.MaxValue);
            content.Add(new StreamContent(stream), "file", file.Name);
            
            try
            {
                var response = await _http.PostAsync("api/trips/upload-events", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading file: {ex.Message}");
                throw;
            }
        }

        public Task<List<TripDto>> GetTripsAsync() =>
            _http.GetFromJsonAsync<List<TripDto>>("api/trips")!;

        public Task<List<TripEventDto>> GetTripEventsAsync(int tripId) =>
            _http.GetFromJsonAsync<List<TripEventDto>>($"api/trips/{tripId}/events")!;

    }
}
