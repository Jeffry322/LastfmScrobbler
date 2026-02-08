using LastfmScrobbler.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LastfmScrobbler.LastfmApiClient
{
    public interface ILastfmClient
    {
        Task<RecentTracksResponse> GetRecentTracksAsync(string username, int limit = 1, CancellationToken cancellationToken = default);
    }
}
