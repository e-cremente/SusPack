using UnityEngine;

namespace InteractionSystem
{
    public class PlayerInteraction : MonoBehaviour
    {
        #region Public Variables
        #endregion
        #region Private Variables
        
        [SerializeField]
        private LayerMask hitLayers = Physics.AllLayers;

        [SerializeField, Tooltip("The maximum distance at which the player can interact with something")]
        private float interactionDistance = 3f;

        private Transform _rayCastTransform;

        private IInteractable _hitInteractable;

        #endregion

        #region Public Properties

        // Temp variable holding the hit object's component that implements the IInteractable interface
        public IInteractable CurrentInteractable
        {
            get => _hitInteractable;
        }

        public Transform InteractionRayCastTransform
        {
            get
            {
                if (_rayCastTransform == null)
                {
                    _rayCastTransform = Camera.main.transform;
                    return _rayCastTransform;
                }

                return _rayCastTransform;
            }
            set => _rayCastTransform = value;
        }
        #endregion

        #region Lifecycle

        void Update()
        {
            LookForInteractable();
        }
        #endregion

        #region Public Methods

        public void Interact()
        {
            if (_hitInteractable != null)
                _hitInteractable.InteractedWith(this);
        }
        #endregion

        #region Private Methods

        private void LookForInteractable()
        {
            // Prepare the ray for the raycast (using any transform set by the player input script, defaulting to the camera's)
            Ray ray = new Ray(InteractionRayCastTransform.position, InteractionRayCastTransform.forward);

            // Prepare results for the raycast operation
            RaycastHit hitInfo;

            // Saving whether the raycast hit something or not
            bool castHit = Physics.Raycast(ray, out hitInfo, interactionDistance, hitLayers);

            // Raycast did hit and the hit object has a component that implements the IInteractable interface
            if (castHit)
            {
                _hitInteractable = hitInfo.transform.gameObject.GetComponent<IInteractable>();
            }
            else
            {
                _hitInteractable = null;
            }
        }
        #endregion
    }
}
