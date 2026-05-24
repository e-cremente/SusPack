using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Flow
{
    public class MouseEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
      
        [SerializeField]
        [Range(1.1f, 2f)]
        private float targetScale = 1.5f;
        private Vector3 targetVectorScale;

        [SerializeField]
        private float lerpingDuration = 0.5f;
        private float timePassed = 0.0f;

        private bool isHover = false;
        private bool justChanged = false;
        private bool isLerping = false;
        private Vector3 initialScale;

        private Vector3 currentInitialScale;
        private Vector3 currentTargetScale;

        void Awake()
        {
            targetVectorScale = new Vector3(targetScale, targetScale, targetScale);
            currentTargetScale = targetVectorScale;
            initialScale = transform.localScale;
            currentInitialScale = initialScale;

            Button button = GetComponent<Button>();
            button.onClick.AddListener(ResetScale);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isLerping = true;
            justChanged = true;
            isHover = true;          
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isLerping = true;
            justChanged = true;
            isHover = false;
        }

        private void OnGUI()
        {
            if(gameObject.activeSelf)
            {
                GUILayout.Box($"{transform.localScale}");
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (isLerping)
            {
                if (justChanged)
                {
                    justChanged = false;
                    if (timePassed > 0)
                    {
                        timePassed = lerpingDuration - timePassed;
                        Vector3 tempScale = currentTargetScale;
                        currentTargetScale = currentInitialScale;
                        currentInitialScale = tempScale;
                    }                       
                }
                float factor = timePassed / lerpingDuration;
                transform.localScale = new Vector3(
                    Mathf.Lerp(currentInitialScale.x, currentTargetScale.x, InOutCubic(factor)),
                    Mathf.Lerp(currentInitialScale.y, currentTargetScale.x, InOutCubic(factor)),
                    0f
                );          
                timePassed += Mathf.Min(Time.deltaTime, lerpingDuration - timePassed);
            }
            
            if(timePassed >= lerpingDuration)
            {
                timePassed = 0.0f;
                isLerping = false;
                currentInitialScale = isHover ? targetVectorScale : initialScale;
                currentTargetScale = isHover ? initialScale : targetVectorScale;
            }
        }

        private void ResetScale()
        {
            transform.localScale = initialScale;
        }

        private float InCubic(float t) => t * t * t;
        private float InOutCubic(float t)
        {
            if (t < 0.5) return InCubic(t * 2) / 2;
            return 1 - InCubic((1 - t) * 2) / 2;
        }
    }
}
