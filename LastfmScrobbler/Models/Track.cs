using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LastfmScrobbler.Models
{
    public sealed class Track
    {
        [JsonPropertyName("artist")]
        public Artist? Artist { get; set; }

        [JsonPropertyName("streamable")]
        public string? Streamable { get; set; }

        [JsonPropertyName("image")]
        public List<ImageItem>? Image { get; set; }

        [JsonPropertyName("mbid")]
        public string? Mbid { get; set; }

        [JsonPropertyName("album")]
        public Album? Album { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("@attr")]
        public TrackAttr? Attr { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("date")]
        public TrackDate? Date { get; set; }
    }
}
