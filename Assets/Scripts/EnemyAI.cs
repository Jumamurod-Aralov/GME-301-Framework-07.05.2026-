using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent _agent;
    [SerializeField] private Transform _startPoint; // Assign in Inspector
    [SerializeField] private Transform _endPoint;   // Assign in Inspector

    void Start()
    {
        transform.position = _startPoint.position; // Spawn at start
        _agent = GetComponent<NavMeshAgent>();
        _agent.SetDestination(_endPoint.position);
    }
}