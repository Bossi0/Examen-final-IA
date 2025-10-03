using System.Collections.Generic;
using UnityEngine;

public class PathMovement : MonoBehaviour
{
    [System.Serializable]

    public class Node
    {
        public Vector3 position;
        public List<int> connectedNodeIndices = new List<int>();

        public Node(Vector3 pos)
        {
            position = pos;
        }
    }

    public List<Node> nodes = new List<Node>();
    public float speed = 5f;
    public bool loop = false;
    public bool randomPathSelection = true;

    private float progress = 0f;
    private int currentNodeIndex = 0;
    private int nextNodeIndex = 0;
    private bool hasReachedEnd = false;
    private List<int> path = new();

    void Start()
    {
        if (nodes.Count == 0)
        {
            nodes.Add(new Node(transform.position));
            nodes.Add(new Node(transform.position + Vector3.forward * 5f));
            nodes[0].connectedNodeIndices.Add(1);
        }
        CalculatePath();
    }

    private void Update()
    {
        float segmenthLength = Vector3.Distance(
            nodes[currentNodeIndex].position,
            nodes[nextNodeIndex].position);

        progress += Time.deltaTime * speed / segmenthLength;

        if (progress >= 1f)
        {
            int currentPathIndex = path.IndexOf(currentNodeIndex);
            if (currentPathIndex < path.Count - 2)
            {
                currentNodeIndex = path[currentPathIndex + 1];
                nextNodeIndex = path[currentPathIndex + 2];
                progress = 0f;
            }
            else
            {
                if (loop)
                {
                    CalculatePath();
                }
                else
                {
                    transform.position = nodes[currentNodeIndex].position;
                    hasReachedEnd = true;
                    return;
                }
            }
        }

        transform.position = Vector3.Lerp(
            nodes[currentNodeIndex].position,
            nodes[nextNodeIndex].position,
            progress);
    }

    void CalculatePath()
    {
        path.Clear();
        if (randomPathSelection) path = GetRandomPath();

        if (path.Count > 0)
        {
            currentNodeIndex = path[0];

            if (path.Count > 1) nextNodeIndex = path[1];
            else
            {
                nextNodeIndex = currentNodeIndex;
                hasReachedEnd = true;
            }
            progress = 0f;
        }
    }

    List<int> GetRandomPath()
    {
        List<int> randomPath = new List<int>();
        if (nodes.Count == 0) return randomPath;

        HashSet<int> visited = new HashSet<int>();
        int current = 0;
        randomPath.Add(current);

        while (true)
        {
            List<int> possibleNext = new List<int>();
            foreach (int connected in nodes[current].connectedNodeIndices)
            {
                if(!visited.Contains(connected))
                {
                    possibleNext.Add(connected);
                }
            }
            if (possibleNext.Count == 0) break;

            int next = possibleNext[Random.Range(0, possibleNext.Count)];
            randomPath.Add(next);
            visited.Add(next);
            current++;
        }
        return randomPath;
    }



    void OnDrawGizmos()
    {
        if (nodes.Count == 0) return;

        Gizmos.color = Color.green;

        for (int i = 0; i < nodes.Count; i++)
        {
            Gizmos.DrawSphere(nodes[i].position, 0.2f);

            foreach (int connectedIndex in nodes[i].connectedNodeIndices)
            {
                if (connectedIndex < nodes.Count)
                {
                    Gizmos.DrawLine(nodes[i].position, nodes[connectedIndex].position);
                }
            }
        }

        if (path.Count > 1)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < path.Count - 1; i++)
            {
                if (path[i] < nodes.Count && path[i+1] < nodes.Count)
                {
                    Gizmos.DrawLine(nodes[path[i]].position, nodes[path[i + 1]].position);
                }
            }
        }
    }
}
