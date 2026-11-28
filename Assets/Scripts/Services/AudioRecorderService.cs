using System;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class AudioRecorderService : MonoBehaviour
{
    [SerializeField] private int maxDurationSeconds = 10;
    [SerializeField] private int sampleRate = 22050;

    private AudioClip rawClip;
    public bool IsRecording { get; private set; }

    public void StartRecording(Action onStarted = null, Action<string> onError = null)
    {
        if (IsRecording)
            return;

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => BeginMicCapture(onStarted, onError);
            callbacks.PermissionDenied += _ => onError?.Invoke("Permiso de micrófono denegado.");
            Permission.RequestUserPermission(Permission.Microphone, callbacks);
            return;
        }
#endif
        BeginMicCapture(onStarted, onError);
    }

    private void BeginMicCapture(Action onStarted, Action<string> onError)
    {
        if(Microphone.devices.Length == 0)
        {
            onError?.Invoke("No se detectó ningún micrófono.");
            return;
        }

        rawClip = Microphone.Start(null, false, maxDurationSeconds, sampleRate);
        IsRecording = true;
        onStarted?.Invoke();
    }

    public AudioClip StopRecording()
    {
        if (!IsRecording)
            return null;

        if(rawClip == null)
        {
            IsRecording = false;
            return null;
        }

        int recordedSamples = Microphone.IsRecording(null) ? Microphone.GetPosition(null) : rawClip.samples;

        Microphone.End(null);
        IsRecording = false;

        if (recordedSamples <= 0)
            return null;

        float[] trimmedData = new float[recordedSamples * rawClip.channels];
        rawClip.GetData(trimmedData, 0);

        AudioClip trimmedClip = AudioClip.Create("RecordedWord", recordedSamples, rawClip.channels, rawClip.frequency, false);
        trimmedClip.SetData(trimmedData, 0);

        Destroy(rawClip);
        rawClip = null;
        return trimmedClip;
    }
}
