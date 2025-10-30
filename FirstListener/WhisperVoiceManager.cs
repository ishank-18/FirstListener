
using FirstListener;
using NAudio.Wave;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

/// <summary>
/// The WhisperVoiceManager class coordinates voice command recognition in a Windows Forms application. 
/// It listens for a wake word, records audio input, transcribes the audio to text using a speech recognition model, and processes recognized commands. 
/// The class manages UI feedback (such as cursor changes), handles timeouts, and ensures thread safety when interacting with the main form. 
/// It uses NAudio for audio capture and manages temporary audio files for processing. 
/// The class prevents concurrent command processing and cleans up resources after each operation.
/// </summary>
public class WhisperVoiceManager
{
    private readonly CommandRecognizer recognizer;
    private readonly CommandProcessor commandProcessor;
    private readonly string modelPath = Path.Combine(@"C:\POC_Repo\FirstListener\FirstListener\Resources\Assets\ggml-base.en.bin");

    private readonly Form mainForm;
    private readonly System.Timers.Timer timeoutTimer;
    private bool isProcessing = false;

    public WhisperVoiceManager(CommandProcessor commandProcessor, MainForm mainForm)
    {
        this.commandProcessor = commandProcessor;
        recognizer = new CommandRecognizer(modelPath);
        this.mainForm = mainForm;

        timeoutTimer = new System.Timers.Timer(10000); // 10 seconds timeout
        timeoutTimer.Elapsed += OnTimeoutElapsed;
        timeoutTimer.AutoReset = false;
    }

    /// <summary>
    /// The OnWakeWordDetectedAsync method is triggered when a wake word is detected by the system. 
    /// It prevents concurrent processing, sets the UI cursor to a waiting state, and starts a timeout timer. 
    /// The method records audio from the microphone for a fixed duration, waits until the audio file is ready, 
    /// and then uses a speech recognizer to convert the audio to text. 
    /// If a valid command is recognized, it is processed; otherwise, a message is logged. 
    /// Finally, the method cleans up the temporary audio file, resets the cursor, and allows further processing.
    /// </summary>
    /// <returns></returns>
    public async Task OnWakeWordDetectedAsync()
    {
        if (isProcessing) return;
        isProcessing = true;

        try
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Wake word detected. Listening for command...");
            SetCursor(Cursors.WaitCursor);
            timeoutTimer.Start();

            string tempPath = GetTempAudioPath();

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Starting recording...");

            await RecordAudioAsync(tempPath, maxDurationSeconds: 5, silenceThreshold: 500, silenceDurationMs: 800);

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Recording complete.");

            timeoutTimer.Stop();

            while (!IsFileReady(tempPath))
            {
                await Task.Delay(100);
            }

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] File ready. Starting transcription...");
            string commandText = await recognizer.RecognizeCommandAsync(tempPath);
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Transcription complete: {commandText}");

            if (!string.IsNullOrWhiteSpace(commandText))
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Processing command...");
                commandProcessor.ProcessCommand(commandText);
            }
            else
            {
                Console.WriteLine("No command recognized.");
            }

            if (File.Exists(tempPath))
            {
                try
                {
                    File.Delete(tempPath);
                    Console.WriteLine("Temporary audio file deleted.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to delete temp audio file: " + ex.Message);
                }
            }
        }
        finally
        {
            SetCursor(Cursors.Default);
            isProcessing = false;
        }
    }


    /// <summary>
    /// The RecordAudioAsync method asynchronously records audio from the default microphone for a specified duration (in seconds) 
    /// and saves it as a WAV file at the given output path. 
    /// It uses NAudio's WaveInEvent to capture audio and WaveFileWriter to write the data. 
    /// The method ensures all audio data is flushed and resources are properly disposed after recording. 
    /// It returns only after the recording has fully stopped and the file is finalized, making it safe for subsequent processing.
    /// </summary>
    /// <param name="outputPath"></param>
    /// <param name="durationSeconds"></param>
    /// <returns></returns>
    private async Task RecordAudioAsync(string outputPath, int maxDurationSeconds = 5, int silenceThreshold = 100, int silenceDurationMs = 1500)
    {
        var waveIn = new WaveInEvent
        {
            WaveFormat = new WaveFormat(16000, 1),
            BufferMilliseconds = 100
        };

        WaveFileWriter writer = null;
        var tcs = new TaskCompletionSource<bool>();
        DateTime? lastSoundTime = null;
        DateTime startTime = DateTime.Now;

        waveIn.DataAvailable += (s, a) =>
        {
            writer?.Write(a.Buffer, 0, a.BytesRecorded);

            short maxSample = 0;
            bool soundDetected = false;

            for (int i = 0; i < a.BytesRecorded; i += 2)
            {
                short sample = BitConverter.ToInt16(a.Buffer, i);
                short absSample = Math.Abs(sample);

                if (absSample > maxSample)
                    maxSample = absSample;

                if (absSample > silenceThreshold)
                {
                    soundDetected = true;
                    break;
                }
            }

            Console.WriteLine($"Max sample: {maxSample}");

            if (soundDetected)
            {
                lastSoundTime = DateTime.Now;
            }
        };

        waveIn.RecordingStopped += (s, a) =>
        {
            try
            {
                writer?.Flush();
                writer?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error disposing writer: " + ex.Message);
            }
            finally
            {
                waveIn.Dispose();
                tcs.SetResult(true);
            }
        };

        writer = new WaveFileWriter(outputPath, waveIn.WaveFormat);
        waveIn.StartRecording();

        while ((DateTime.Now - startTime).TotalSeconds < maxDurationSeconds)
        {
            if (lastSoundTime.HasValue)
            {
                var silenceTime = (DateTime.Now - lastSoundTime.Value).TotalMilliseconds;
                Console.WriteLine($"Silence duration: {silenceTime} ms");

                if (silenceTime > silenceDurationMs)
                {
                    Console.WriteLine("Silence detected. Stopping recording early.");
                    break;
                }
            }

            await Task.Delay(100);
        }

        waveIn.StopRecording();
        await tcs.Task;
    }

    private bool IsFileReady(string path)
    {
        try
        {
            using (FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                return true;
            }
        }
        catch (IOException)
        {
            return false;
        }
    }

    private string GetTempAudioPath()
    {
        return Path.Combine(Path.GetTempPath(), $"command_{Guid.NewGuid()}.wav");
    }

    private void OnTimeoutElapsed(object sender, ElapsedEventArgs e)
    {
        Console.WriteLine("Speech timeout reached. Cancelling operation.");
        SetCursor(Cursors.Default);
    }

    /// <summary>
    /// Sets the cursor for the main form to the specified cursor. If called from a thread other than the UI thread,
    /// the method uses Invoke to marshal the cursor change to the UI thread, ensuring thread safety.
    /// </summary>
    /// <param name="cursor"></param>
    private void SetCursor(Cursor cursor)
    {
        if (mainForm.InvokeRequired)
        {
            mainForm.Invoke(new Action(() => mainForm.Cursor = cursor));
        }
        else
        {
            mainForm.Cursor = cursor;
        }
    }
}
