using InteractionSystem;
using UnityEngine;

namespace Objects
{
    public class Door : MonoBehaviour, IInteractable
    {
        #region Public Events

        public delegate void WonDelegate();

        public event WonDelegate Won;
        #endregion
        #region Private Variables

        private int packagesLeft;

        private bool canBeOpened = false;
        #endregion
        #region Public Methods

        public void SubscribeToPackageEvent(Package package)
        {
            package.Collected += OnPackagedCollected;
        }

        public void UpdatePackageCount(int total)
        {
            packagesLeft = total;
        }

        public void InteractedWith(PlayerInteraction i)
        {
            if (canBeOpened)
            {
                Won?.Invoke();
                Debug.Log("Opened");
            }
            else
            {
                // LOCKED SOUND
                Debug.Log("Closed");
            }
        }
        #endregion
        #region Private Methods
    
        private void OnPackagedCollected()
        {
            packagesLeft--;
            if (packagesLeft == 0)
            {
                Debug.Log("The door can be opened!");
                canBeOpened = true;
            }
        }
        #endregion
    }
}
