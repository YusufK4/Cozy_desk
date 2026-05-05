using UnityEngine;

namespace CozyInteractions
{
    public class LampInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Light lampLight;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip toggleClip;
        [SerializeField] private bool startsOn = true;

        private void Awake()
        {
            if (lampLight == null)
            {
                lampLight = GetComponentInChildren<Light>();
            }

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }

            if (lampLight != null)
            {
                lampLight.enabled = startsOn;
            }
        }

        public void Interact()
        {
            if (lampLight == null)
            {
                return;
            }

            lampLight.enabled = !lampLight.enabled;

            if (audioSource != null && toggleClip != null)
            {
                audioSource.PlayOneShot(toggleClip);
            }
        }
    }
}
