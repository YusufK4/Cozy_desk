using UnityEngine;

namespace CozyInteractions
{
    public class RadioInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip toggleClip;
        [SerializeField] private AudioClip[] musicPool;
        [SerializeField] private bool startsOn;

        private AudioClip currentTrack;

        private void Awake()
        {
            if (musicSource == null)
            {
                musicSource = GetComponent<AudioSource>();
            }

            if (sfxSource == null)
            {
                sfxSource = GetComponent<AudioSource>();
            }

            if (startsOn)
            {
                StartRadio();
            }
            else
            {
                StopRadio();
            }
        }

        public void Interact()
        {
            if (musicSource == null)
            {
                return;
            }

            if (musicSource.isPlaying)
            {
                StopRadio();
            }
            else
            {
                StartRadio();
            }

            if (sfxSource != null && toggleClip != null)
            {
                sfxSource.PlayOneShot(toggleClip);
            }
        }

        private void StartRadio()
        {
            if (musicSource == null || musicPool == null || musicPool.Length == 0)
            {
                return;
            }

            AudioClip chosenTrack = GetRandomTrack();
            if (chosenTrack == null)
            {
                return;
            }

            musicSource.loop = true;
            musicSource.clip = chosenTrack;
            musicSource.Play();
            currentTrack = chosenTrack;
        }

        private void StopRadio()
        {
            if (musicSource == null)
            {
                return;
            }

            musicSource.Stop();
        }

        private AudioClip GetRandomTrack()
        {
            if (musicPool == null || musicPool.Length == 0)
            {
                return null;
            }

            if (musicPool.Length == 1)
            {
                return musicPool[0];
            }

            AudioClip candidate = musicPool[Random.Range(0, musicPool.Length)];
            while (candidate == currentTrack)
            {
                candidate = musicPool[Random.Range(0, musicPool.Length)];
            }

            return candidate;
        }
    }
}
