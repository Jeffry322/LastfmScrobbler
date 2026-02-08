using LastfmScrobbler.Models;
using System.Net.Http;
using System.Text.Json;

namespace LastfmScrobbler.LastfmApiClient
{
    public sealed class LastfmClient : ILastfmClient
    {
        private readonly HttpClient _httpClient;

        public LastfmClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<RecentTracksResponse> GetRecentTracksAsync(string username, int limit = 1, CancellationToken cancellationToken = default)
        {
            const string key = "YOUR_API_KEY";
            var response = await _httpClient.GetAsync($"http://ws.audioscrobbler.com/2.0/?method=user.getrecenttracks&user={username}&api_key={key}&limit=1&format=json",
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<RecentTracksResponse>(json) ?? new RecentTracksResponse();
        }
    }
}
