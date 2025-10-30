using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using System;

/// <summary>
/// The AudioDeviceNotificationClient class implements the IMMNotificationClient interface from NAudio to listen for audio device changes on Windows. 
/// It is designed to react specifically when the default audio input device (microphone) for the console role changes.
/// </summary>
public class AudioDeviceNotificationClient : IMMNotificationClient
{
    private readonly Action onDeviceChanged;

    public AudioDeviceNotificationClient(Action onDeviceChanged)
    {
        this.onDeviceChanged = onDeviceChanged;
    }

    public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId)
    {
        if (flow == DataFlow.Capture && role == Role.Console)
        {
            Console.WriteLine("Default input device changed.");
            onDeviceChanged?.Invoke();
        }
    }

    public void OnDeviceAdded(string pwstrDeviceId) { }
    public void OnDeviceRemoved(string pwstrDeviceId) { }
    public void OnDeviceStateChanged(string pwstrDeviceId, DeviceState dwNewState) { }
    public void OnPropertyValueChanged(string pwstrDeviceId, PropertyKey key) { }
}
