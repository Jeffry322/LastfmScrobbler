using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LastfmScrobbler.Models
{
    public sealed class RecentTracks
    {
        [JsonPropertyName("track")]
        public List<Track>? Track { get; set; }

        [JsonPropertyName("@attr")]
        public RecentTracksAttr? Attr { get; set; }
    }

    public sealed class RecentTracksResponse
    {
        [JsonPropertyName("recenttracks")]
        public RecentTracks? RecentTracks { get; set; }
    }
}
