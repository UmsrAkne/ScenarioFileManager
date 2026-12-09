using System.IO;
using NAudio.Wave;
using NVorbis;

namespace ScenarioFileManager.Utils
{
    public class VorbisWaveStream : WaveStream
    {
        private VorbisReader? vorbisReader;
        private float volume = 1.0f;

        public VorbisWaveStream(string filePath)
        {
            vorbisReader = new VorbisReader(filePath);
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(vorbisReader.SampleRate, vorbisReader.Channels);
        }

        public VorbisWaveStream(Stream stream)
        {
            vorbisReader = new VorbisReader(stream);
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(vorbisReader.SampleRate, vorbisReader.Channels);
        }

        public override WaveFormat WaveFormat { get; }

        public override long Length
        {
            get
            {
                if (vorbisReader == null)
                {
                    return 0;
                }

                return vorbisReader.TotalSamples * vorbisReader.Channels * sizeof(float);
            }
        }

        public override long Position
        {
            get
            {
                if (vorbisReader == null)
                {
                    return 0;
                }

                return vorbisReader.SamplePosition * vorbisReader.Channels * sizeof(float);
            }

            set
            {
                if (vorbisReader != null)
                {
                    var bytesPerSample = vorbisReader.Channels * sizeof(float);
                    var samplePos = bytesPerSample > 0 ? value / bytesPerSample : 0;
                    vorbisReader.SamplePosition = Math.Clamp(samplePos, 0, vorbisReader.TotalSamples);
                }
            }
        }

        public float Volume
        {
            get => volume;
            set => volume = Math.Clamp(value, 0.0f, 1.0f);
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (vorbisReader == null)
            {
                return 0;
            }

            var floatCount = count / sizeof(float);
            if (floatCount <= 0)
            {
                return 0;
            }

            var floatBuffer = new float[floatCount];
            var samplesRead = vorbisReader.ReadSamples(floatBuffer, 0, floatCount);
            if (samplesRead <= 0)
            {
                return 0;
            }

            if (Math.Abs(volume - 1.0f) > 0.0001f)
            {
                for (var i = 0; i < samplesRead; i++)
                {
                    floatBuffer[i] *= volume;
                }
            }

            var bytesToCopy = samplesRead * sizeof(float);
            Buffer.BlockCopy(floatBuffer, 0, buffer, offset, bytesToCopy);
            return bytesToCopy;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                vorbisReader?.Dispose();
                vorbisReader = null;
            }

            base.Dispose(disposing);
        }
    }
}
