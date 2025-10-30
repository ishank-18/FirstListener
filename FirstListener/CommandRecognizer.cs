using System;
using System.IO;
using System.Threading.Tasks;
using Whisper.net;

/// <summary>
/// The CommandRecognizer class provides functionality to transcribe spoken commands from WAV audio files using a Whisper speech-to-text model.
/// </summary>
public class CommandRecognizer
{
    private readonly WhisperProcessor processor;

    public CommandRecognizer(string modelPath)
    {
        var factory = WhisperFactory.FromPath(modelPath);
        processor = factory.CreateBuilder().Build();
    }

    public async Task<string> RecognizeCommandAsync(string wavFilePath)
    {
        byte[] audioBytes = File.ReadAllBytes(wavFilePath);
        using var memoryStream = new MemoryStream(audioBytes);

        var segments = processor.ProcessAsync(memoryStream);

        string fullText = "";
        await foreach (var segment in segments)
        {
            fullText += segment.Text;
        }

        return fullText.Trim();
    }
}
