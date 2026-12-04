using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager instance;
        private AudioSource source;

        private void Awake()
        {
            instance = this;
            source = GetComponent<AudioSource>();
        }
        public void PlayOneShoot(AudioData data)
        {
            source.PlayOneShot(data.clip, data.volume);
        }
    }
    [Serializable]
    public class AudioData 
    {
        public AudioClip clip;
        public float volume;
    }

}