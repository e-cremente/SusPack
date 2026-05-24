using UnityEngine;
using UnityEngine.AI;

namespace AI
{
    public class EnemyPatrol : MonoBehaviour
    {
        public Transform[] waypoints; // Waypoints of the path
        private int currentWaypointIndex = 0;
        private NavMeshAgent agent;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            if (waypoints.Length > 0)
                agent.SetDestination(waypoints[currentWaypointIndex].position);
        }

        void Update()
        {
            if (agent.remainingDistance < 0.5f && !agent.pathPending)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                agent.SetDestination(waypoints[currentWaypointIndex].position);
            }
        }
    }

}