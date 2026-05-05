using UnityEngine;

namespace CozyInteractions
{
    public class OneShotInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip interactionClip;

        private void Awake()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        public void Interact()
        {
            if (audioSource != null && interactionClip != null)
            {
                audioSource.PlayOneShot(interactionClip);
            }
        }
    }
}
