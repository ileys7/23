using UnityEngine;
using System.Collections;

public class SoundManager : SimpleSingleton<SoundManager>
{
    private const float DefaultVolume = 0.8f;

    private SoundManager()
    {

    }

    public AudioSource PlaySound(AudioClip sfx, Vector3 location, float volume = DefaultVolume)
    {
        if (sfx == null)
            return null;

        GameObject temporaryAudioHost = new GameObject("audio");
        temporaryAudioHost.transform.position = location;
        AudioSource audioSource = temporaryAudioHost.AddComponent<AudioSource>() as AudioSource;
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.Play();
        GameObject.Destroy(temporaryAudioHost, sfx.length);

        return audioSource;
    }

    public AudioSource PlaySoundDelayed(AudioClip sfx, Vector3 location, float delay, float volume = DefaultVolume)
    {
        if (sfx == null)
            return null;

        GameObject temporaryAudioHost = new GameObject("audio");
        temporaryAudioHost.transform.position = location;
        AudioSource audioSource = temporaryAudioHost.AddComponent<AudioSource>() as AudioSource;
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.PlayDelayed(delay);
        GameObject.Destroy(temporaryAudioHost, delay + sfx.length);

        return audioSource;
    }

    public AudioSource PlaySoundLoop(AudioClip sfx, Vector3 location, float volume = DefaultVolume)
    {
        if (sfx == null)
            return null;

        GameObject temporaryAudioHost = new GameObject("audio");
        temporaryAudioHost.transform.position = location;
        AudioSource audioSource = temporaryAudioHost.AddComponent<AudioSource>() as AudioSource;
        audioSource.clip = sfx;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.Play();

        return audioSource;
    }
}