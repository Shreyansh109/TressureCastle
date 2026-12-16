using UnityEngine;

public static class GameAudioSettings
{
    private const string MasterVolumeKey = "GameAudioSettings.MasterVolume";
    private const string MutedKey = "GameAudioSettings.Muted";

    public static float MasterVolume { get; private set; } = 1f;
    public static bool IsMuted { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        IsMuted = PlayerPrefs.GetInt(MutedKey, 0) != 0;
        Apply();
    }

    public static void SetMasterVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
        PlayerPrefs.Save();
        Apply();
    }

    public static void SetMuted(bool isMuted)
    {
        IsMuted = isMuted;
        PlayerPrefs.SetInt(MutedKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();
        Apply();
    }

    private static void Apply()
    {
        AudioListener.volume = IsMuted ? 0f : MasterVolume;
    }
}
