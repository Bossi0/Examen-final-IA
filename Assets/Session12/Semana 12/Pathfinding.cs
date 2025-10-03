using System;
using UnityEngine;
using System.Collections.Generic;


public class Pathfinding : MonoBehaviour
{
    [SerializeField] private Transform seeker;
    private Grid grid;

    [SerializeField] private float speed = 5f;
    [SerializeField] private int currentWaypoint = 0;
    [SerializeField] private List<Node> currentPath;
    private bool hasPath = false;

    private void Awake()
    {
        grid = GetComponent<Grid>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray rayCast = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(rayCast, out RaycastHit hit))
            {
                FindPath(seeker.position, hit.point);
                currentWaypoint = 0;
                hasPath = true;
            }
        }
        //FindPath(seeker.position, target.position);
        if (hasPath)
        {
            MoveAlongPath();
        }
    }

    void MoveAlongPath()
    {
        if (currentPath == null || currentPath.Count == 0 || currentWaypoint >= currentPath.Count)
        {
            hasPath = false;
            return;
        }

        Vector3 targetPos = currentPath[currentWaypoint].worldPosition;
        targetPos.y = seeker.position.y;

        seeker.position = Vector3.MoveTowards(seeker.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(seeker.position, targetPos) < 0.1f)
        {
            currentWaypoint++;
        }
    }

    private void FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node node = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < node.fCost || openSet[i].fCost == node.fCost && openSet[i].hCost < node.hCost)
                {
                    node = openSet[i];
                }
            }

            openSet.Remove(node);
            closedSet.Add(node);

            if (node == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(node))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour)) continue;

                int newCost = node.gCost + GetDistance(node, neighbour);

                if (newCost < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newCost;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = node;

                    if (!openSet.Contains(neighbour)) openSet.Add(neighbour);
                }
            }
        }
    }

    private void RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();

        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        currentPath = path;
        grid.path = path;
    }


    private int GetDistance(Node nodeA, Node nodeB)
    {
        int distanceX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int distanceY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        if (distanceX > distanceY)
        {
            return 14 * distanceY + 10 * (distanceX - distanceY);
        }
        return 14 * distanceX + 10 * (distanceY - distanceX);
    }
}
