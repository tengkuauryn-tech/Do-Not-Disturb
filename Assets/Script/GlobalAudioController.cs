using UnityEngine;
using UnityEngine.UI;

public class GlobalAudioController : MonoBehaviour
{
    [Header("Hubungkan Slider di Scene Ini")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Slider textSpeedSlider;

    private const string BGM_KEY = "DND_BGM_Volume";
    private const string SFX_KEY = "DND_SFX_Volume";

    private void Start()
    {
        // 1. Ambil pengaturan tersimpan (default 1f agar sesuai Gameplay)
        float savedBGM = PlayerPrefs.GetFloat(BGM_KEY, 1f);
        float savedSFX = PlayerPrefs.GetFloat(SFX_KEY, 1f);
        int savedSpeed = PlayerPrefs.GetInt("TextSpeed", 1); // 0=Slow, 1=Normal, 2=Fast

        // 2. Terapkan ke UI Slider & pasang listener
        if (bgmSlider != null)
        {
            bgmSlider.value = savedBGM;
            bgmSlider.onValueChanged.RemoveAllListeners();
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFX;
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (textSpeedSlider != null)
        {
            textSpeedSlider.value = savedSpeed;
            textSpeedSlider.onValueChanged.RemoveAllListeners();
            textSpeedSlider.onValueChanged.AddListener(SetTextSpeed);
        }

        // 3. Terapkan volume ke AudioSource di Main Menu
        ApplyVolumeToAllAudio(savedBGM, savedSFX);
    }

    public void SetBGMVolume(float value)
    {
        PlayerPrefs.SetFloat(BGM_KEY, value);
        PlayerPrefs.Save();
        ApplyVolumeToAllAudio(value, PlayerPrefs.GetFloat(SFX_KEY, 1f));
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(SFX_KEY, value);
        PlayerPrefs.Save();
        ApplyVolumeToAllAudio(PlayerPrefs.GetFloat(BGM_KEY, 1f), value);
    }

    public void SetTextSpeed(float value)
    {
        PlayerPrefs.SetInt("TextSpeed", Mathf.RoundToInt(value));
        PlayerPrefs.Save();
    }

    private void ApplyVolumeToAllAudio(float bgmVol, float sfxVol)
    {
        AudioSource[] allSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource source in allSources)
        {
            if (source.loop || source.gameObject.name.ToLower().Contains("bgm"))
                source.volume = bgmVol;
            else
                source.volume = sfxVol;
        }
    }
}