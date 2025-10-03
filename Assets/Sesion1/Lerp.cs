using UnityEngine;

public class Lerp : MonoBehaviour
{
    [SerializeField] private float lerpedValue = 0f;
    [SerializeField] private float duration = 3f;

    private float timeElapsed = 0;
    private float start = 0;
    private float end = 1;
    private void Start()
    {
        print(Mathf.Lerp(0, 100, 0.5f));
    }

    private void Update()
    {
        if(timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            lerpedValue = Mathf.Lerp(start, end, t);
            timeElapsed += Time.deltaTime;
        }
        else
        {
            lerpedValue = end;
        }    
        print (lerpedValue);
    }

}
