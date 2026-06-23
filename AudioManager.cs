using UnityEngine;
using System.Collections.Generic;

public enum SFXType
{
    cardflip,
    correctmatch,
    wrongmatch
}

[System.Serializable]
public class SFXEntry
{
    public SFXType type;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("SFX Clips")]
    [SerializeField] private List<SFXEntry> sfxEntries = new List<SFXEntry>();
    [SerializeField] AudioClip musicClip;

    private Dictionary<SFXType, SFXEntry> sfxDict;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

      //  DontDestroyOnLoad(gameObject);

        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();

        sfxDict = new Dictionary<SFXType, SFXEntry>();
        foreach (var entry in sfxEntries)
        {
            if (!sfxDict.ContainsKey(entry.type))
                sfxDict.Add(entry.type, entry);
        }
    }

    private void Start()
    {
      //  PlayMusic(musicClip);
    }

    // --- SFX ---
    public static void PlaySFX(SFXType type)
    {
        if (Instance == null) return;

        if (Instance.sfxDict.TryGetValue(type, out SFXEntry entry))
        {
            Instance.sfxSource.PlayOneShot(entry.clip, entry.volume);
        }
    }

    // --- MUSIC ---
    public static void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (Instance == null || clip == null) return;

        Instance.musicSource.clip = clip;
        Instance.musicSource.loop = loop;
        Instance.musicSource.Play();
    }

    public static void StopMusic()
    {
        if (Instance == null) return;
        Instance.musicSource.Stop();
    }
}
