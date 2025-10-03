using UnityEngine;
using System.Collections.Generic;

public class PathCreator : MonoBehaviour
{
    [SerializeField] private List<Transform> pathNodes = new List<Transform>();
    [SerializeField] private bool loopPath = true;
    [SerializeField] private float nodeRadius = 1f;
    [SerializeField] private Color pathColor = Color.green;

    public float NodeRadius => nodeRadius;
    public Transform[] PathNodes => pathNodes.ToArray();

    private void OnDrawGizmos()
    {
        if (pathNodes == null || pathNodes.Count < 2) return;

        Gizmos.color = pathColor;

        for (int i = 0; i < pathNodes.Count; i++)
        {
            if (pathNodes[i] == null) continue;

            Gizmos.DrawWireSphere(pathNodes[i].position, nodeRadius);

            if (i < pathNodes.Count - 1 && pathNodes[i+1] != null)
            {
                Gizmos.DrawLine(pathNodes[i].position, pathNodes[i+1].position);
            }
            else if (loopPath && pathNodes[0] != null)
            {
                Gizmos.DrawLine(pathNodes[i].position, pathNodes[0].position);
            }
        }
    }

    public void AddNote()
    {
        GameObject newNode = new GameObject("PathNode_" + pathNodes.Count);
        newNode.transform.SetParent(transform);
        newNode.transform.position = pathNodes.Count > 0 ?
            pathNodes[pathNodes.Count - 1].position + Vector3.forward * 2f :
            transform.position;
        pathNodes.Add(newNode.transform);
    }

    public void RemoveNode(int index)
    {
        if (index >= 0 && index < pathNodes.Count)
        {
            if (Application.isPlaying) Destroy(pathNodes[index].gameObject);
            else DestroyImmediate(pathNodes[index].gameObject);
            
            pathNodes.RemoveAt(index);
        }
    }
}
