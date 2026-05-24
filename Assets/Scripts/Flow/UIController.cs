using UnityEngine;
using InputAssembly;
using UnityEngine.InputSystem;

namespace Flow
{
    public class UIController : MonoBehaviour
    {
        private PauseMenuManager pauseMenu;
        private InputManager uiInput;

        public InputActionReference uiPause;

        void OnEnable()
        {
            uiPause.action.performed += HandlePause;
        }

        void OnDisable()
        {
            uiPause.action.performed -= HandlePause;
        }

        private void HandlePause(InputAction.CallbackContext context)
        {
            uiInput.playerControls = false;
            pauseMenu.PauseGame();
        }

        public void LinkToPauseMenu(PauseMenuManager pauseMenu, InputManager uiInput)
        {
            this.pauseMenu = pauseMenu;
            this.pauseMenu.inputManager = uiInput;
            this.uiInput = uiInput;
            uiInput.uiControls = true;
        }
    }
}
