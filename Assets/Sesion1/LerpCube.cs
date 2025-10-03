using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class LerpCube : MonoBehaviour
{
    [SerializeField] private Transform A = null;
    [SerializeField] private Transform B = null;
    //[SerializeField] private float speed = 1f;
    [SerializeField] private bool pingPong = false;
    [SerializeField] private float duration = 3f;

    //private float lerpProgress = 0;
    //private bool movingForward = true;
    void Start()
    {
        StartCoroutine(LerpBetweenPoint());
    }


    void Update()
    {
        if (Input.GetKeyDown("Space"))
        {
            StartCoroutine(LerpBetweenPoint());
        }

        /*if (movingForward)
        {
            lerpProgress += Time.deltaTime * speed;
            if (lerpProgress >= 1f)
            {
                lerpProgress = 1f;
                if (pingPong) movingForward = false;
                else lerpProgress = 0;
            }
        }
        else
        {
            lerpProgress -= Time.deltaTime * speed;
            if (lerpProgress <= 0)
            {
                lerpProgress = 0f;
                movingForward = true;
            }
        }

        transform.position = Vector3.Lerp(A.position, B.position, lerpProgress);*/
    }

    private IEnumerator LerpBetweenPoint()
    {
        while (true)
        {
            yield return LerpToTarget(A, B, duration);
            if (!pingPong) break;

            yield return LerpToTarget(B, A, duration);
        }
    }

    /*private IEnumerator LerpToTarget(Transform from, Transform to, float lerpDepuration)
    {
        float elapsedTime = 0f;
        while(elapsedTime < lerpDepuration)
        {
            float t = elapsedTime / lerpDepuration;
            transform.position = Vector3.Lerp(from.position, to.position, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = to.position;
    }*/

    private async Task LerpToTarget(Transform From, Transform To, float lerpDuration)
    {
        float elapsedTime = 0;
        while (elapsedTime < lerpDuration)
        {
            float t = elapsedTime / lerpDuration;
            transform.position = Vector3.Lerp(From.position, To.position, t);

            elapsedTime += Time.deltaTime;
            await Task.Yield();
        }
        transform.position = To.position;
    }
}
