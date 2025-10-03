using System.Collections.Generic;
using UnityEngine;

public class NuevoMonoBehaviourScript : MonoBehaviour
{
    [System.Serializable]

    public class BezierPoint
    {
        public Vector3 anchorPoint;
        public Vector3 controlPoint1;
        public Vector3 controlPoint2;

        public BezierPoint(Vector3 position)
        {
            anchorPoint = position;
            controlPoint1 = position + Vector3.down * 2f;
            controlPoint2 = position + Vector3.up * 2f;
        }
    }

    [Header("Configuracion de curva")]
    [SerializeField] private List<BezierPoint> bezierPoints = new List<BezierPoint>();
    [Range(0.05f, 0.2f)]
    [SerializeField] private float resolution = 0.05f;

    [Space()]
    [Header("Configuracion de movimiento")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool lookForward = true;

    [Space()]
    [Header("Visualizacion")]
    [SerializeField] private bool showAnchors = true;
    [SerializeField] private bool showControls = true;
    [SerializeField] private bool showPath = true;
    [SerializeField] private bool loop = true;

    [SerializeField] private Color anchorColor = Color.red;
    [SerializeField] private Color controlColor = Color.blue;
    [SerializeField] private Color pathColor = Color.cyan;

    private List<Vector3> calculatePath = new List<Vector3>();
    private float progress = 0f;
    private bool movingForward = true;
    private float cachedPathLength = 0f;

    void Start()
    {
        if (bezierPoints.Count < 2)
        {
            bezierPoints.Add(new BezierPoint(transform.position));
            bezierPoints.Add(new BezierPoint(transform.position + Vector3.right * 5f));
        }
        GenerateBezierPath();
    }

    void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            GenerateBezierPath();
            return;
        }
#endif
        if (calculatePath.Count < 2) return;
        MoveAlongPath();
    }

    private void GenerateBezierPath()
    {
        calculatePath.Clear();
        if (bezierPoints.Count < 2) return;
        for (int i = 0; i < bezierPoints.Count - 1; i++)
        {
            BezierPoint start = bezierPoints[i];
            BezierPoint end = bezierPoints[i + 1];

            int steps = Mathf.CeilToInt(1f / resolution);
            for (int j = 0; j <= steps; j++)
            {
                float t = j / (float)steps;
                calculatePath.Add(CubicBezierCurve(start.anchorPoint, start.controlPoint2, end.controlPoint1, end.anchorPoint, t));
            }
        }
        cachedPathLength = CalculatePathLength();
    }

    Vector3 Lerp(Vector3 a, Vector3 b, float t)
    {
        return a + (b - a) * t;
    }

    Vector3 QuadraticBezierCurve(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        Vector3 p0 = Lerp(a, b, t);
        Vector3 p1 = Lerp(b, c, t);
        return Lerp(p0, p1, t);
    }

    Vector3 CubicBezierCurve(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        Vector3 p0 = QuadraticBezierCurve(a, b, c, t);
        Vector3 p1 = QuadraticBezierCurve(b, c, d, t);
        return Lerp(p0, p1, t);
    }

    private void MoveAlongPath()
    {
        if (movingForward)
        {
            progress += Time.deltaTime * speed / cachedPathLength;
            if (progress >= 1f)
            {
                if (loop) progress = 0f;
                else movingForward = false;
            }
        }
        else
        {
            progress -= Time.deltaTime * speed / cachedPathLength;
            if (progress <= 0f) movingForward = true;
        }

        transform.position = GetPositionAtProgress(progress);

        if (lookForward && progress < 0.99f)
        {
            Vector3 nextPos = GetPositionAtProgress(Mathf.Clamp01(progress + 0.01f));
            transform.LookAt(nextPos);
        }
    }

    Vector3 GetPositionAtProgress(float t)
    {
        if (calculatePath.Count == 0) return transform.position;

        t = Mathf.Clamp01(t);

        int index = Mathf.FloorToInt(t * (calculatePath.Count - 1)); 

        if (index >= calculatePath.Count - 1) return calculatePath[calculatePath.Count - 1];

        float localT = (t * (calculatePath.Count - 1)) - index;
        return Lerp(calculatePath[index], calculatePath[index + 1], localT);
    }

    float CalculatePathLength()
    {
        float length = 0f;
        for (int i = 0; i < calculatePath.Count - 1; i++)
        {
            length += Vector3.Distance(calculatePath[i], calculatePath[i + 1]);
        }
        return length;
    }

    void OnDrawGizmos()
    {
        if (!showAnchors && !showControls && !showPath) return;
        if (showAnchors )
        {
            Gizmos.color = anchorColor;
            foreach(var point in bezierPoints)
            {
                Gizmos.DrawSphere(point.anchorPoint, 0.2f);
            }
        }

        if (showControls )
        {
            Gizmos.color = controlColor;
            foreach(var point in bezierPoints)
            {
                Gizmos.DrawSphere(point.controlPoint1, 0.15f);
                Gizmos.DrawSphere(point.controlPoint2, 0.15f);
                Gizmos.DrawLine(point.anchorPoint, point.controlPoint1);
                Gizmos.DrawLine(point.anchorPoint, point.controlPoint2);
            }
        }

        if (showPath && calculatePath.Count > 1)
        {
            Gizmos.color = pathColor;
            for (int i = 0;i < calculatePath.Count -1 ;i++)
            {
                Gizmos.DrawLine(calculatePath[i], calculatePath[i + 1]);
            }
        }
    }
}
