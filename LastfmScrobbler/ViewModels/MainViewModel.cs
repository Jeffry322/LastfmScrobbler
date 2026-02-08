using LastfmScrobbler.Commands;
using LastfmScrobbler.LastfmApiClient;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LastfmScrobbler.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private readonly ILastfmClient _lastfmClient;
        public ICommand LoadTrackCommand { get; }

        public MainViewModel(ILastfmClient lastfmClient)
        {
            _lastfmClient = lastfmClient;
            LoadTrackCommand = new RelayCommand(LoadCurrentTrack, CanLoadTrack);
        }

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    Trace.WriteLine($"Property changed to {value}");
                    OnPropertyChanged();
                    ((RelayCommand)LoadTrackCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private string? _trackName;
        public string? TrackName
        {
            get => _trackName;
            set
            {
                if (_trackName != value)
                {
                    _trackName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string? _artistName;
        public string? ArtistName
        {
            get => _artistName;
            set
            {
                if (_artistName != value)
                {
                    _artistName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? _albumName;
        public string? AlbumName
        {
            get => _albumName;
            set
            {
                if (_albumName != value)
                {
                    _albumName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string? _albumUrl;
        public string? AlbumUrl
        {
            get => _albumUrl;
            set
            {
                if (_albumUrl != value)
                {
                    _albumUrl = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ShowTrackInfo));
                    ((RelayCommand)LoadTrackCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        private string? _isNowPlayingRaw;
        public bool IsNowPlaying
        {
            get => _isNowPlayingRaw == "true" || _isNowPlayingRaw == "1";
            set
            {
                _isNowPlayingRaw = value ? "true" : "false";
                OnPropertyChanged();
            }
        }

        private bool _hasTrackData;
        public bool HasTrackData
        {
            get => _hasTrackData;
            set
            {
                if (_hasTrackData != value)
                {
                    _hasTrackData = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ShowEmptyState));
                    OnPropertyChanged(nameof(ShowTrackInfo));
                }
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
        public bool ShowTrackInfo => !_isLoading && !string.IsNullOrEmpty(ArtistName);
        public bool ShowEmptyState => !_isLoading && !HasTrackData && !HasError;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool CanLoadTrack()
        {
            return !IsLoading && !string.IsNullOrEmpty(Username);
        }


        private async Task LoadCurrentTrack()
        {
            ErrorMessage = string.Empty;
            HasTrackData = false;
            IsLoading = true;

            try
            {
                var track = await _lastfmClient.GetRecentTracksAsync(Username);
                var currentTrack = track.RecentTracks?.Track?.FirstOrDefault();

                if (currentTrack is null)
                {
                    ErrorMessage = "No tracks found for this user.";
                    return;
                }

                TrackName = currentTrack.Name;
                ArtistName = currentTrack.Artist?.Name;
                AlbumName = currentTrack.Album?.Name;
                AlbumUrl = currentTrack.Image?.Where(i => i.Size == "large").Select(i => i.Text).FirstOrDefault();
                _isNowPlayingRaw = currentTrack.Attr?.NowPlaying;
                OnPropertyChanged(nameof(IsNowPlaying));

                HasTrackData = true;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading track: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
