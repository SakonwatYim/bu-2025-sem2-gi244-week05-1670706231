using UnityEngine;

public class DestroyOutOfBound : MonoBehaviour
{
    private float topBound;
    private float lowerBound;
    private float offset = 5f;

    void Start()
    {
        float halfHeight = Camera.main.orthographicSize;

        topBound = Camera.main.transform.position.x + halfHeight + offset;
        lowerBound = Camera.main.transform.position.x - halfHeight - offset;
    }

    void Update()
    {
        if (transform.position.x > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.x < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}