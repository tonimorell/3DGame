using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Enemy that chases the player using a NavMeshAgent (UF5 extension).
/// Touching the player costs one life.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyChaser : MonoBehaviour
{
    [SerializeField] private Transform target;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag(GameConstants.PlayerTag);
            if (player == null)
            {
                return;
            }
            target = player.transform;
        }

        agent.SetDestination(target.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConstants.PlayerTag))
        {
            return;
        }

        Debug.Log("Player caught by the enemy!");
        GameManager.Instance.LoseLife();
    }
}
