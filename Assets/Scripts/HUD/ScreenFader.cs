using UnityEngine;
using UnityEngine.UI;
using System.Collections;


namespace HUDSystem
{
    public class ScreenFader : MonoBehaviour
    {
        public Image blackScreen;
        public Image logo;
        public float fadeDuration = 2f;
        public float waitTime = 3f;

        void Start()
        {

            StartCoroutine(WaitAndFadeOut());
        }

        private IEnumerator WaitAndFadeOut()
        {

            blackScreen.gameObject.SetActive(true);
            logo.gameObject.SetActive(true);


            Color blackScreenColor = blackScreen.color;
            Color logoColor = logo.color;
            blackScreenColor.a = 1f;
            logoColor.a = 1f;

            blackScreen.color = blackScreenColor;
            logo.color = logoColor;




            yield return new WaitForSeconds(waitTime);


            float elapsedTime = 0f;
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;


                blackScreenColor.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
                logoColor.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);

                blackScreen.color = blackScreenColor;
                logo.color = logoColor;

                yield return null;
            }


            blackScreenColor.a = 0f;
            logoColor.a = 0f;

            blackScreen.color = blackScreenColor;
            logo.color = logoColor;

            blackScreen.gameObject.SetActive(false);
            logo.gameObject.SetActive(false);
        }


        public void HideBlackScreen()
        {
            blackScreen.gameObject.SetActive(false);
            logo.gameObject.SetActive(false);
        }

        public void ShowBlackScreen()
        {
            blackScreen.gameObject.SetActive(true);
            logo.gameObject.SetActive(true);
        }
    }
}