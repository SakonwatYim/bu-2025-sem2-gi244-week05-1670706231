using UnityEngine;

public class DestroyOutOfBound : MonoBehaviour
{
    private float topBound;
    private float lowerBound;

    void Start()
    {
        float halfHeight = Camera.main.orthographicSize;

        topBound = Camera.main.transform.position.z + halfHeight;
        lowerBound = Camera.main.transform.position.z - halfHeight;
    }

    void Update()
    {
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}