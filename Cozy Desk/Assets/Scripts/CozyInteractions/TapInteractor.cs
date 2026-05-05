using UnityEngine;
using UnityEngine.EventSystems;

namespace CozyInteractions
{
    public class TapInteractor : MonoBehaviour
    {
        [SerializeField] private Camera interactionCamera;
        [SerializeField] private LayerMask interactableLayers = ~0;
        [SerializeField] private float maxDistance = 20f;

        private void Awake()
        {
            if (interactionCamera == null)
            {
                interactionCamera = Camera.main;
            }
        }

        private void Update()
        {
            if (TryGetTapPosition(out Vector2 tapPosition))
            {
                TryInteract(tapPosition);
            }
        }

        private bool TryGetTapPosition(out Vector2 position)
        {
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                position = Input.GetTouch(0).position;
                return true;
            }

            if (Input.GetMouseButtonDown(0))
            {
                position = Input.mousePosition;
                return true;
            }

            position = Vector2.zero;
            return false;
        }

        private void TryInteract(Vector2 screenPosition)
        {
            if (interactionCamera == null)
            {
                return;
            }

            if (EventSystem.current != null)
            {
                if (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                {
                    return;
                }

                if (Input.touchCount == 0 && EventSystem.current.IsPointerOverGameObject())
                {
                    return;
                }
            }

            Ray ray = interactionCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayers))
            {
                if (hit.collider.TryGetComponent(out IInteractable interactable))
                {
                    interactable.Interact();
                }
            }
        }
    }
}
