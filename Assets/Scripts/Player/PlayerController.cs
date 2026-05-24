using UnityEngine;
using UnityEngine.InputSystem;
using InputAssembly;
using InteractionSystem;

namespace PlayerAssembly
{
    public class PlayerController : MonoBehaviour
    {
        private Player controlledPlayer;
        private PlayerInteraction interact;
        private FirstPersonCamera firstPersonCamera;
        private InputManager playerInput;

        public InputActionReference moveControls;
        public InputActionReference lookControls;
        public InputActionReference crouchControl;
        public InputActionReference sprintControl;
        public InputActionReference interactControl;
        public InputActionReference shootControl;
        public InputActionReference reloadControl;

        void OnEnable()
        {
            moveControls.action.performed += HandleMove;
            moveControls.action.canceled += HandleMove;
            lookControls.action.performed += HandleLook;
            crouchControl.action.performed += HandleCrouch;
            crouchControl.action.canceled += HandleCrouch;
            sprintControl.action.performed += HandleSprint;
            sprintControl.action.canceled += HandleSprint;
            interactControl.action.performed += HandleInteract;
            shootControl.action.performed += HandleShoot;
            reloadControl.action.performed += HandleReload;
        }

        void OnDisable()
        {
            moveControls.action.performed -= HandleMove;
            moveControls.action.canceled -= HandleMove;
            lookControls.action.performed -= HandleLook;
            crouchControl.action.performed -= HandleCrouch;
            crouchControl.action.canceled -= HandleCrouch;
            sprintControl.action.performed -= HandleSprint;
            sprintControl.action.canceled -= HandleSprint;
            interactControl.action.performed -= HandleInteract;
            shootControl.action.performed -= HandleShoot;
            reloadControl.action.performed -= HandleReload;
        }

        public void LinkToPlayer(Player player, InputManager input, FirstPersonCamera firstPersonCamera)
        {
            controlledPlayer = player;
            interact = controlledPlayer.GetComponent<PlayerInteraction>();
            playerInput = input;
           // playerInput.playerControls = true;
            this.firstPersonCamera = firstPersonCamera;
            this.firstPersonCamera.VirtualCamera.Follow = controlledPlayer.cameraOffset;
        }

        private void HandleMove(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                controlledPlayer.Move(Vector3.zero);
                return;
            }
                
            Vector2 movement = context.ReadValue<Vector2>();
            Vector3 convertedMovement = new Vector3(movement.x, 0, movement.y);
            controlledPlayer.Move(convertedMovement);
        }

        private void HandleLook(InputAction.CallbackContext context)
        {
            Vector2 deltaInput = context.ReadValue<Vector2>();
            firstPersonCamera.Rotate(deltaInput);
            controlledPlayer.transform.rotation = Quaternion.Euler(0f, firstPersonCamera.currentRotation.x, 0f);
        }

        private void HandleCrouch(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                controlledPlayer.TryToStand();
                return;
            }

            controlledPlayer.Crouch();
        }

        private void HandleSprint(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                controlledPlayer.Walk();
                return;
            }

            controlledPlayer.Sprint();
        }

        private void HandleInteract(InputAction.CallbackContext context)
        {
            interact.Interact();
        }

        private void HandleShoot(InputAction.CallbackContext context)
        {
            controlledPlayer.weapon.Shoot();
        }

        private void HandleReload(InputAction.CallbackContext context)
        {
            controlledPlayer.weapon.Reload();
        }
    }
}
