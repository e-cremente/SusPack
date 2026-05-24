using UnityEngine;
using UnityEngine.InputSystem;

namespace InputAssembly
{
    public class InputManager : MonoBehaviour
    {

        [Header("Controls Scheme")]
        [SerializeField]
        private InputActionAsset controls;

        private InputActionMap _playerControls;
        private InputActionMap _uiControls;

        public bool uiControls
        {
            get
            {
                return _uiControls.enabled;
            }
            set
            {
                if(value)
                    _uiControls.Enable();
                else
                    _uiControls.Disable();
            }
        }

        public bool playerControls
        {
            get
            {
                return _playerControls.enabled;
            }
            set
            {
                if(value)
                    _playerControls.Enable();
                else
                    _playerControls.Disable();
            }
        }

        private const string PLAYER_MAP_NAME = "Player";
        private const string UI_MAP_NAME = "UI";

        // Start is called before the first frame update
        void Awake()
        {
            _uiControls = controls.FindActionMap(UI_MAP_NAME);
            _playerControls = controls.FindActionMap(PLAYER_MAP_NAME);
        }
    }
}
