using Raylib_cs;

namespace dot8.IO;

public class Audio : IDisposable
{
    private readonly AudioStream _stream;
    private readonly float[] _buffer;
    private readonly int _sampleRate = 44100;
    private readonly int _frequency = 440;
    private bool _playing = false;

    public Audio()
    {
        _stream = Raylib.LoadAudioStream((uint)_sampleRate, 32, 1);
        _buffer = new float[_sampleRate / 10]; // 0.1s of audio

        // Pre-fill buffer with sine wave
        for (int i = 0; i < _buffer.Length; i++)
            _buffer[i] = (float)Math.Sin(2 * Math.PI * _frequency * i / _sampleRate);

        Raylib.PlayAudioStream(_stream);
    }

    public void Beep()
    {
        _playing = true;
    }

    public void Update()
    {
        if (_playing && Raylib.IsAudioStreamProcessed(_stream))
        {
            Raylib.UpdateAudioStream(_stream, _buffer, _buffer.Length);
            _playing = false;
        }
    }

    public void Dispose()
    {
        Raylib.StopAudioStream(_stream);
        Raylib.UnloadAudioStream(_stream);
    }
}