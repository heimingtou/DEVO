using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SoundManager 
{
    // Start is called before the first frame update
   public enum Sound
    {
        ClickClose,
        ClickOpen,
        update,
        buyTower,
        levelUp,
        Victory,
        Defeat,
        coin,
        treasure

    }
   public static void PlaySound(Sound sound)
    {
        GameObject soundGameObject = new GameObject("Sound");
        AudioSource audioSource= soundGameObject.AddComponent<AudioSource>();
        audioSource.PlayOneShot(GetAudioClip(sound));
    }
    private static AudioClip GetAudioClip(Sound sound)
    {
        foreach(GameAsset.SoundAudioClip soundAudioClip in GameAsset.instance.soundAudioClipArray)
        {
            if (soundAudioClip.sound == sound)
            {
                return soundAudioClip.audioClip;
            }
        }
        return null;
    }
}
