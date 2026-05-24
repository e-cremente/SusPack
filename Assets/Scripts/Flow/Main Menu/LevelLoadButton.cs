using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Flow
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class LevelLoadButton : MonoBehaviour
    {
        #region Public delegates
        public delegate void LevelLoadButtonDelegate(LevelLoadButton button);
        #endregion
        #region Public events
        public event LevelLoadButtonDelegate OnClick = null;
        #endregion
        #region Public variables
        [System.NonSerialized]
        public LevelDescriptor level;
        [Header("Layout")]
        [SerializeField]
        private Graphic mainBodyGraphic;
        [SerializeField]
        private TMP_Text label;
        #endregion
        #region Private variables
        private Button button;
        #endregion
        #region Lifecycle
        void Awake()
        {
            button = GetComponent<Button>();
        }

        void OnEnable()
        {
            button.onClick.AddListener(Clicked);
        }
        void OnDisable()
        {
            button.onClick.RemoveListener(Clicked);
        }
        #endregion
        #region Public methods
        public void Setup(LevelDescriptor levelDescriptor)
        {
            level = levelDescriptor;

            label.text = level.displayName;
            mainBodyGraphic.color = level.displayColor;
        }
        #endregion
        #region Private methods
        private void Clicked() => OnClick?.Invoke(this);
        #endregion
    }
}
