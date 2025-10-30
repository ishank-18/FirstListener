using NAudio;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wave;
using Pv;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// The WakeWordListener class provides real-time wake word detection using a microphone input. 
/// It leverages the Porcupine engine for keyword spotting and NAudio for audio capture.
/// </summary>
public class WakeWordListener : IDisposable
{
    private readonly Porcupine porcupine;
    private WaveInEvent waveIn;
    private readonly Queue<short> audioBuffer;
    private readonly Func<Task> onWakeWordDetected;

    /// <summary>
    /// Initializes a new instance of the <see cref="WakeWordListener"/> class, configuring the Porcupine wake word engine
    /// with the specified access key, model, and keyword files, and sets up the audio input device for real-time detection.
    /// </summary>
    /// <param name="accessKey">The access key for the Porcupine engine.</param>
    /// <param name="modelPath">The file path to the Porcupine model (.pv) file.</param>
    /// <param name="keywordPath">The file path to the Porcupine keyword (.ppn) file.</param>
    /// <param name="onWakeWordDetectedCallback">The callback function to invoke when the wake word is detected.</param>
    public WakeWordListener(string accessKey, string modelPath, string keywordPath, Func<Task> onWakeWordDetectedCallback)
    {
        onWakeWordDetected = onWakeWordDetectedCallback;

        porcupine = Porcupine.FromKeywordPaths(
            accessKey: accessKey,
            modelPath: modelPath,
            keywordPaths: new List<string> { keywordPath },
            sensitivities: new List<float> { 0.65f }
        );

        audioBuffer = new Queue<short>(porcupine.FrameLength);

        InitializeWaveIn();
    }

    private void InitializeWaveIn()
    {
        waveIn = new WaveInEvent
        {
            WaveFormat = new WaveFormat(porcupine.SampleRate, 16, 1)
        };

        waveIn.DataAvailable += OnDataAvailable;
    }

    /// <summary>
    /// Starts the audio recording process using the configured WaveInEvent device.
    /// This method enables real-time audio capture for wake word detection.
    /// </summary>
    public void Start() => waveIn?.StartRecording();

    /// <summary>
    /// Stops the audio recording process using the configured WaveInEvent device.
    /// This method halts real-time audio capture for wake word detection.
    /// </summary>
    public void Stop() => waveIn?.StopRecording();

    /// <summary>
    /// The Restart method stops and disposes of the current audio input device, reinitializes it, and then restarts audio recording. 
    /// This is typically used to handle scenarios such as audio device changes, ensuring the wake word listener continues to function without interruption.
    /// </summary>
    public void Restart()
    {
        Console.WriteLine("[WakeWordListener] Restarting due to device change...");

        try
        {
            if (waveIn != null)
            {
                try
                {
                    if (WaveIn.DeviceCount > 0)
                    {
                        waveIn.StopRecording();
                    }
                    else
                    {
                        Console.WriteLine("[WakeWordListener] No input devices available to stop.");
                    }
                }
                catch (MmException ex)
                {
                    Console.WriteLine($"[WakeWordListener] Warning: Failed to stop recording: {ex.Message}");
                }

                waveIn.Dispose();
                waveIn = null;
            }

            if (WaveIn.DeviceCount > 0)
            {
                InitializeWaveIn();
                Start();
            }
            else
            {
                Console.WriteLine("[WakeWordListener] No input devices available to restart.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WakeWordListener] Error during restart: {ex}");
        }
    }


    /// <summary>
    /// The OnDataAvailable method is an event handler that processes incoming audio data from the microphone in real time. 
    /// It is triggered whenever new audio data is available from the WaveInEvent device.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnDataAvailable(object sender, WaveInEventArgs e)
    {
        //Console.WriteLine("[WakeWordListener] Audio data received...");
        for (int i = 0; i < e.BytesRecorded; i += 2)
        {
            try
            {
                short sample = (short)((e.Buffer[i + 1] << 8) | e.Buffer[i]);
                audioBuffer.Enqueue(sample);

                if (audioBuffer.Count >= porcupine.FrameLength)
                {
                    short[] frame = new short[porcupine.FrameLength];
                    for (int j = 0; j < porcupine.FrameLength; j++)
                        frame[j] = audioBuffer.Dequeue();

                    int result = porcupine.Process(frame);
                    if (result >= 0)
                    {
                        _ = onWakeWordDetected?.Invoke();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                Console.WriteLine($"[WakeWordListener] Exception in OnDataAvailable: {ex}");
            }
        }
    }

    public void Dispose()
    {
        Stop();
        waveIn?.Dispose();
        porcupine?.Dispose();
    }
}
