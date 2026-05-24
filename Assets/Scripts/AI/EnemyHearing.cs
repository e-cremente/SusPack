using System;
using UnityEngine;

namespace AI
{
    public class EnemyHearing : MonoBehaviour
    {
        [NonSerialized]
        public Transform player;
        public float hearingRadius = 5f;

        public bool CanHearPlayer()
        {
            return Vector3.Distance(transform.position, player.position) <= hearingRadius;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, hearingRadius);
        }
        [ContextMenu("Change Hearing Distance")]
        public void ChangeHearingDistance(float distance)
        {
            hearingRadius = distance;
        }

    }

}
