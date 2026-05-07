using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent _agent;
    [SerializeField] private Transform _endPoint;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.SetDestination(_endPoint.position);
    }

    void Update()
    {
        // Check if reached end point
        if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
        {
            SpawnManager.Instance.ReturnEnemyToPool(gameObject);
        }
    }
}