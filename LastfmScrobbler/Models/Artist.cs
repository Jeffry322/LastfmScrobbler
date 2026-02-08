using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LastfmScrobbler.Models
{
    public sealed class Artist
    {
        [JsonPropertyName("#text")]
        public string? Name { get; set; } = string.Empty;

        [JsonPropertyName("mbid")]
        public string? Mbid { get; set; } = string.Empty;
    }
}
