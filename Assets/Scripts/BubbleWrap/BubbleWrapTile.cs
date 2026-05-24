using System.Collections;
using UnityEngine;
using PlayerAssembly;
using AI;
using UnityEngine.Audio;

namespace SharedInLevels
{
    public class BubbleWrapTile : MonoBehaviour
    {
        #region Private Variables

        [Header("Audio")]
        public AudioMixerGroup audioMixerGroup;
        public AudioClip[] bubbleWrapPop;
        [Range(0, 1)]
        public float bubbleWrapPopVolume = 1f;

        private MeshRenderer meshRenderer = null;

        [SerializeField]
        private Material tileDestroyedMaterial;

        private Player player;
        #endregion
        #region Lifecycle

        private void Awake()
        {
            meshRenderer = GetComponentInChildren<MeshRenderer>();
        }

        #endregion
        #region Public Methods

        public void DeinitializeTile()
        {
            // Reducing this tile's scale in order to avoid any z-fight
            transform.localScale *= 0.9f;
            //StartCoroutine(DissolveTile(5));

            foreach (Collider collider in GetComponents<BoxCollider>())
            {
                Destroy(collider);
            }

        }
        #endregion
        #region Private Methods


        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Enemy"))
            {
                AudioManager.instance.PlaySoundClip3D(bubbleWrapPop[Random.Range(0, bubbleWrapPop.Length)], transform, audioMixerGroup, bubbleWrapPopVolume);
                DeinitializeTile();
                if (other.gameObject.CompareTag("Player"))
                {
                    player = other.gameObject.GetComponent<Player>();
                    player.currentPluriballImpulseTime = player.pluriballImpulseTime;
                }
                else if (other.gameObject.CompareTag("Enemy"))
                {
                    other.gameObject.GetComponent<EnemyAI>().Slow();
                }
            }
        }

        private IEnumerator DissolveTile(float time)
        {
            float currentTime = 0;
            while (currentTime < time)
            {
                currentTime += Time.deltaTime;
                float t = currentTime / time;
                Color currentColor = Color.Lerp(meshRenderer.material.color, tileDestroyedMaterial.color, t);
                meshRenderer.material.color = currentColor;
                yield return null;
            }

            Destroy(this);
        }
        #endregion
    }
}
