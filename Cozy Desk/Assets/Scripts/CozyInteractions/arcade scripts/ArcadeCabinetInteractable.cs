using System.Collections;
using UnityEngine;

namespace CozyInteractions
{
    public class ArcadeCabinetInteractable : MonoBehaviour, IInteractable
    {
        [Header("References")]
        [SerializeField] private Transform cabinetRoot;
        [SerializeField] private Transform focusedPoint;
        [SerializeField] private ArcadeInput arcadeInput;
        [SerializeField] private ArcadeTetrisGame tetrisGame;
        [SerializeField] private TapInteractor tapInteractor;
        [SerializeField] private GameObject arcadeControlsUi;

        [Header("Transition")]
        [SerializeField] private float transitionDuration = 0.4f;

        private Vector3 startPosition;
        private Quaternion startRotation;
        private Coroutine transitionRoutine;
        private bool isOpen;

        private void Awake()
        {
            if (cabinetRoot == null)
            {
                cabinetRoot = transform;
            }

            startPosition = cabinetRoot.position;
            startRotation = cabinetRoot.rotation;

            if (arcadeInput != null)
            {
                arcadeInput.ExitPressed += ExitArcade;
            }

            SetOpenState(false, true);
        }

        private void OnDestroy()
        {
            if (arcadeInput != null)
            {
                arcadeInput.ExitPressed -= ExitArcade;
            }
        }

        public void Interact()
        {
            if (isOpen)
            {
                return;
            }

            EnterArcade();
        }

        public void EnterArcade()
        {
            SetOpenState(true, false);
        }

        public void ExitArcade()
        {
            SetOpenState(false, false);
        }

        private void SetOpenState(bool open, bool instant)
        {
            isOpen = open;

            if (arcadeControlsUi != null)
            {
                arcadeControlsUi.SetActive(open);
            }

            if (tapInteractor != null)
            {
                tapInteractor.enabled = !open;
            }

            if (tetrisGame != null)
            {
                if (open)
                {
                    tetrisGame.StartSession();
                }
                else
                {
                    tetrisGame.StopSession();
                }
            }

            Vector3 targetPosition = open && focusedPoint != null ? focusedPoint.position : startPosition;
            Quaternion targetRotation = open && focusedPoint != null ? focusedPoint.rotation : startRotation;

            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
            }

            if (instant)
            {
                cabinetRoot.SetPositionAndRotation(targetPosition, targetRotation);
                return;
            }

            transitionRoutine = StartCoroutine(AnimateCabinet(targetPosition, targetRotation));
        }

        private IEnumerator AnimateCabinet(Vector3 targetPosition, Quaternion targetRotation)
        {
            Vector3 initialPosition = cabinetRoot.position;
            Quaternion initialRotation = cabinetRoot.rotation;
            float elapsed = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);

                cabinetRoot.position = Vector3.Lerp(initialPosition, targetPosition, eased);
                cabinetRoot.rotation = Quaternion.Slerp(initialRotation, targetRotation, eased);
                yield return null;
            }

            cabinetRoot.SetPositionAndRotation(targetPosition, targetRotation);
            transitionRoutine = null;
        }
    }
}
