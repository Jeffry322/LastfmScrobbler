using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LastfmScrobbler.Models
{
    public sealed class RecentTracksAttr
    {
        [JsonPropertyName("user")]
        public string? User { get; set; }

        [JsonPropertyName("totalPages")]
        public string? TotalPages { get; set; }

        [JsonPropertyName("page")]
        public string? Page { get; set; }

        [JsonPropertyName("perPage")]
        public string? PerPage { get; set; }

        [JsonPropertyName("total")]
        public string? Total { get; set; }
    }
}
