using System.Runtime.InteropServices;
using System.Text;

internal static class GoalSound
{
    private const int SampleRate = 44100;
    private const uint SoundMemory = 0x0004;
    private const uint SoundNoDefault = 0x0002;

    public static bool PlayWindows(bool completed)
    {
        byte[] sound = completed ? ReadCompletionSound() : CreateEventWave();
        return PlaySound(sound, IntPtr.Zero, SoundMemory | SoundNoDefault);
    }

    private static byte[] ReadCompletionSound()
    {
        using Stream source = typeof(GoalSound).Assembly.GetManifestResourceStream("GoalCompletionClap.wav")
            ?? throw new InvalidOperationException("The completion sound is missing.");
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        return buffer.ToArray();
    }

    private static byte[] CreateEventWave()
    {
        // Give wireless audio devices time to start before the short tone.
        int leadInSamples = SampleRate;
        int samples = SampleRate * 3 / 5;
        int dataLength = (leadInSamples + samples) * sizeof(short);

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream, Encoding.ASCII);
        writer.Write(Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataLength);
        writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(SampleRate);
        writer.Write(SampleRate * sizeof(short));
        writer.Write((short)sizeof(short));
        writer.Write((short)16);
        writer.Write(Encoding.ASCII.GetBytes("data"));
        writer.Write(dataLength);

        writer.Write(new byte[leadInSamples * sizeof(short)]);
        WriteTone(writer, 330, samples);

        return stream.ToArray();
    }

    private static void WriteTone(BinaryWriter writer, int frequency, int samples)
    {
        int fadeSamples = SampleRate / 100;
        for (int i = 0; i < samples; i++)
        {
            double envelope = Math.Min(1.0, Math.Min((double)i / fadeSamples, (double)(samples - 1 - i) / fadeSamples));
            double wave = Math.Sin(2 * Math.PI * frequency * i / SampleRate);
            writer.Write((short)(wave * envelope * 16000));
        }
    }

    [DllImport("winmm.dll", EntryPoint = "PlaySoundW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PlaySound(byte[] sound, IntPtr module, uint flags);
}
