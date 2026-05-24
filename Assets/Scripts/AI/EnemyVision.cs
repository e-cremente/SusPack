using UnityEngine;

namespace AI
{
    public class EnemyVision : MonoBehaviour
    {
        public Transform player;
        public float viewRadius = 10f; // Max distance the enemy can see
        public float viewAngle = 45f;  // Vision angle
        public LayerMask playerMask;   // Layer of player 
        public LayerMask obstacleMask; // Layer of obstacle

        public bool CanSeePlayer()
        {
            // Ceck if the player is within the maximum distance
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer > viewRadius)
                return false;

            // Ceck if the player is within the vision angle
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, directionToPlayer) < viewAngle / 2)
            {
                // Ceck if there are obstacles between the enemy and the player
                if (!Physics.Raycast(transform.position, directionToPlayer, distanceToPlayer, obstacleMask))
                {
                    return true;
                }
            }
            return false;
        }


        void OnDrawGizmos()
        {
            // Drop a sphere at the transform's position
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, viewRadius);

            // Drow the field of view
            Vector3 fovLine1 = Quaternion.Euler(0, viewAngle / 2, 0) * transform.forward * viewRadius;
            Vector3 fovLine2 = Quaternion.Euler(0, -viewAngle / 2, 0) * transform.forward * viewRadius;

            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + fovLine1);
            Gizmos.DrawLine(transform.position, transform.position + fovLine2);
        }
    }

}