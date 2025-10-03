using System.Collections.Generic;
using UnityEngine;

public class Dijkstra : MonoBehaviour
{
    [SerializeField] private List<Transform> waypoints = new List<Transform>();
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float connectionDistance = 5f;

    private Dictionary<Transform, float> distances = new Dictionary<Transform, float>();
    private Dictionary<Transform, Transform> previous = new Dictionary<Transform, Transform>();
    private List<Transform> path = new List<Transform>();
    private List<Transform> visited = new List<Transform>();
    private Transform current;
    
    private void Start()
    {
        
    }

    
    void Update()
    {
        
    }
}
