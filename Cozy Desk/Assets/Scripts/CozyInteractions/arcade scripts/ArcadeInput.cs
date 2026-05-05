using System;
using UnityEngine;

namespace CozyInteractions
{
    public class ArcadeInput : MonoBehaviour
    {
        public event Action ExitPressed;

        private bool leftPressed;
        private bool rightPressed;
        private bool rotatePressed;
        private bool downPressed;
        private bool actionPressed;
        private bool virtualDownHeld;

        private void Update()
        {
            leftPressed |= Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
            rightPressed |= Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
            rotatePressed |= Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
            downPressed |= Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
            actionPressed |= Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ExitPressed?.Invoke();
            }
        }

        public bool ConsumeLeft()
        {
            bool value = leftPressed;
            leftPressed = false;
            return value;
        }

        public bool ConsumeRight()
        {
            bool value = rightPressed;
            rightPressed = false;
            return value;
        }

        public bool ConsumeRotate()
        {
            bool value = rotatePressed;
            rotatePressed = false;
            return value;
        }

        public bool ConsumeDownPress()
        {
            bool value = downPressed;
            downPressed = false;
            return value;
        }

        public bool ConsumeAction()
        {
            bool value = actionPressed;
            actionPressed = false;
            return value;
        }

        public bool IsDownHeld()
        {
            return Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) || virtualDownHeld;
        }

        public void SetDownHeld(bool held)
        {
            virtualDownHeld = held;
        }

        public void PressLeft() => leftPressed = true;
        public void PressRight() => rightPressed = true;
        public void PressRotate() => rotatePressed = true;
        public void PressDown() => downPressed = true;
        public void PressAction() => actionPressed = true;
        public void PressExit() => ExitPressed?.Invoke();
    }
}
