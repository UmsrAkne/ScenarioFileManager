using System.IO;
using NAudio.Wave;
using ScenarioFileManager.Utils;

namespace ScenarioFileManager.ViewModels
{
    public class AudioPlayerViewModel : BindableBase, IDisposable
    {
        private IWavePlayer? waveOut;
        private WaveStream? waveStream;
        private AudioFileReader? audioFileReader;
        private VorbisWaveStream? vorbisStream;

        private string? currentFileName;
        private bool isPlaying;
        private float volume = 0.5f;

        public AudioPlayerViewModel()
        {
            StopCommand = new DelegateCommand(Stop, () => IsPlaying);
        }

        public string? CurrentFileName
        {
            get => currentFileName;
            private set => SetProperty(ref currentFileName, value);
        }

        public bool IsPlaying
        {
            get => isPlaying;
            private set
            {
                if (SetProperty(ref isPlaying, value))
                {
                    StopCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public float Volume
        {
            get => volume;
            set
            {
                if (SetProperty(ref volume, Math.Clamp(value, 0.0f, 1.0f)))
                {
                    ApplyVolume();
                }
            }
        }

        public DelegateCommand StopCommand { get; }

        public void Play(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                return;
            }

            Stop();

            try
            {
                var extension = Path.GetExtension(filePath).ToLowerInvariant();
                if (extension == ".ogg")
                {
                    vorbisStream = new VorbisWaveStream(filePath);
                    waveStream = vorbisStream;
                }
                else
                {
                    audioFileReader = new AudioFileReader(filePath);
                    waveStream = audioFileReader;
                }

                ApplyVolume();

                var waveOutEvent = new WaveOutEvent();
                waveOutEvent.PlaybackStopped += OnPlaybackStopped;
                waveOutEvent.Init(waveStream);
                waveOut = waveOutEvent;

                waveOut.Play();
                CurrentFileName = Path.GetFileName(filePath);
                IsPlaying = true;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error playing audio file: {filePath}", ex);
                Stop();
            }
        }

        public void Stop()
        {
            if (waveOut != null)
            {
                waveOut.PlaybackStopped -= OnPlaybackStopped;
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }

            if (waveStream != null)
            {
                waveStream.Dispose();
                waveStream = null;
                audioFileReader = null;
                vorbisStream = null;
            }

            IsPlaying = false;
            CurrentFileName = null;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                waveOut?.Dispose();
                waveStream?.Dispose();
                audioFileReader?.Dispose();
                vorbisStream?.Dispose();
                Stop();
            }
        }

        private void ApplyVolume()
        {
            if (audioFileReader != null)
            {
                audioFileReader.Volume = volume;
            }
            else if (vorbisStream != null)
            {
                vorbisStream.Volume = volume;
            }
        }

        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            Stop();
        }
    }
}
