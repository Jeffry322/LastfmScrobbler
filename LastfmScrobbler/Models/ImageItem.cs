using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LastfmScrobbler.Models
{
    public sealed class ImageItem
    {
        [JsonPropertyName("size")]
        public string? Size { get; set; }

        [JsonPropertyName("#text")]
        public string? Text { get; set; }
    }
}
