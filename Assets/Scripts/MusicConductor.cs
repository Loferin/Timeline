using UnityEngine;

public class MusicConductor : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float bpm = 120f;
    [SerializeField] private float firstBeatOffset = 0f;

    public AudioSource MusicSource => musicSource;
    public float SecondsPerBeat => 60f / bpm;
    public float SongTime { get; private set; }
    public int CurrentBeat { get; private set; }

    private double dspSongStartTime;

    private void Start()
    {
        if (musicSource == null)
        {
            Debug.LogError("MusicConductor: AudioSource is not assigned.");
            enabled = false;
            return;
        }

        dspSongStartTime = AudioSettings.dspTime + 0.1;
        musicSource.PlayScheduled(dspSongStartTime);
    }

    private void Update()
    {
        SongTime = (float)(AudioSettings.dspTime - dspSongStartTime) - firstBeatOffset;
        if (SongTime < 0f) SongTime = 0f;

        CurrentBeat = Mathf.FloorToInt(SongTime / SecondsPerBeat);
    }

    public float GetBeatProgress()
    {
        return (SongTime % SecondsPerBeat) / SecondsPerBeat;
    }

    public float DistanceToNearestBeat()
    {
        float beatProgress = GetBeatProgress();
        return Mathf.Min(beatProgress, 1f - beatProgress) * SecondsPerBeat;
    }

    public bool IsInTempo(float tempoWindowSeconds)
    {
        return DistanceToNearestBeat() <= tempoWindowSeconds;
    }
}