using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour {
    public enum SoundId {
        None,
        Howl,
        Bark,
        Woof
    }

    public static SoundManager Instance;
    [SerializeField] private AudioSource audioSource;
    private readonly Dictionary<SoundId, AudioClip> sounds = new();
    private AudioClip bark;
    private AudioClip howl;
    private AudioClip woof;


    public void Awake() {
        Instance = this;
        howl = Resources.Load("dogHowlingAtMoon") as AudioClip;
        woof = Resources.Load("dogWoof") as AudioClip;
        bark = Resources.Load("labradorBarkingShort") as AudioClip;
        sounds.Add(SoundId.Howl, howl);
        sounds.Add(SoundId.Bark, bark);
        sounds.Add(SoundId.Woof, woof);
    }

    public void PlaySound(SoundId soundId) {
        audioSource.PlayOneShot(sounds[soundId]);
    }
}