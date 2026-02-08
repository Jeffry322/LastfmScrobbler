using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LastfmScrobbler.Models
{
    public sealed class TrackAttr
    {
        [JsonPropertyName("nowplaying")]
        public string? NowPlaying { get; set; }
    }
}
