using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

public class MatrixMovement : MonoBehaviour
{
    [System.Serializable]
    public class Node
    {
        public Vector3 position;
        public Node (Vector3 pos)
        {
            position = pos;
        }
    }

    public List<Node> nodes = new List<Node>();
    public bool[,] adjacencyMatrix;
    public float speed = 5f;
    public bool loop = false;
    public bool randomPathSelection = false;

    private float progress = 0f;
    private int currentNodeIndex = 0;
    private int nextNodeIndex = 0;
    private bool reachedEnd = false;
    private List<int> path = new List<int>();

    void Start()
    {
        InitializeGraph();
        CalculatePath();
    }

    void InitializeGraph()
    {
        if (nodes.Count == 0)
        {
            nodes.Add(new Node(transform.position));
            nodes.Add(new Node(transform.position + Vector3.forward * 5f));

            adjacencyMatrix = new bool[2,2];
            adjacencyMatrix[0,1] = true;
            adjacencyMatrix[1, 0] = true;
        }
        else
        {
            ResizeMatrix();
        }
    }

    void ResizeMatrix()
    {
        int size = nodes.Count;
        bool[,] newMatrix = new bool[size,size];

        int minSize = Mathf.Min(size, adjacencyMatrix?.GetLength(0) ?? 0);
        for (int i = 0; i < minSize; i++)
        {
            for (int j = 0; j < minSize; j++)
            {
                newMatrix[i,j] = adjacencyMatrix[i,j];
            }
        }

        adjacencyMatrix = newMatrix;
    }

    void CalculatePath()
    {
        path.Clear();
        if (nodes.Count == 0) return;
        if (randomPathSelection)
        {
            path = GetRandomPath();
        }
        else
        {
            path = GetSimplePath();
        }

        if (path.Count > 0)
        {
            currentNodeIndex = path[0];
            if (path.Count > 1)
            {
                nextNodeIndex = path[1];
            }
            else
            {
                nextNodeIndex = currentNodeIndex;
                reachedEnd = true;
            }
            progress = 0f;
        }
    }

    List<int> GetSimplePath()
    {
        List<int> simplePath = new List<int>();

        if (nodes.Count == 0) return simplePath;

        simplePath = FindPath(0, nodes.Count - 1);

        if (simplePath.Count == 0)
        {
            simplePath.Add(0);
        }

        return simplePath;
    }

    
    List<int> GetRandomPath()
    {
        List<int> randomPath = new List<int>();
        if (nodes.Count == 0) return randomPath;

        HashSet<int> visited = new HashSet<int>();
        int current = 0;
        randomPath.Add(current);
        visited.Add(current);

        while (true)
        {
            List<int> possibleNext = new List<int>();
            for (int i=0; i < nodes.Count; i++)
            {
                if (adjacencyMatrix[current, i] && !visited.Contains(i))
                {
                    possibleNext.Add(i);
                }
            }

            if (possibleNext.Count == 0) break;

            int next = possibleNext[Random.Range(0, possibleNext.Count)];
            randomPath.Add(next);
            visited.Add(next);
            current = next;
        }

        return randomPath;
    }

    List<int> FindPath(int start, int end)
    {
        Queue<List<int>> queue = new Queue<List<int>>();
        HashSet<int> visited = new HashSet<int>();

        queue.Enqueue(new List<int> { start });
        visited.Add(start);

        while (queue.Count > 0)
        {
            List<int> currentPath = queue.Dequeue();
            int lastNode = currentPath[currentPath.Count - 1];

            if (lastNode == end) return currentPath;

            for (int i = 0; i < nodes.Count; i ++)
            {
                if (adjacencyMatrix[lastNode, i] && !visited.Contains(i))
                {
                    List<int> newPath = new List<int>(currentPath) { i};
                    queue.Enqueue(newPath);
                    visited.Add(i);
                }
            }
        }

        return new List<int>();
    }

    void Update()
    {
        if (path.Count < 2 || reachedEnd) return;

        float segmenthLength = Vector3.Distance(
            nodes[currentNodeIndex].position,
            nodes[nextNodeIndex].position);

        progress += Time.deltaTime * speed / segmenthLength;

        if (progress >= 1)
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
                    reachedEnd = true;
                    return;
                }
            }
        }

        transform.position = Vector3.Lerp(
            nodes[currentNodeIndex].position,
            nodes[nextNodeIndex].position,
            progress);
    }


}
