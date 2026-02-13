using UnityEngine;



public class Food : MonoBehaviour
{
    public int attackPoint = 5;


    void OnTriggerEnter(Collider other)
    {
        var health = other.GetComponent<HealthV1>();
        if (health != null)
        {
            health.TakeDamage(attackPoint);
        }
        Destroy(gameObject);
    }

    
    void OnTriggerEnter2(Collider other)
    {
        if (other.TryGetComponent(out HealthV1 health))
        {
            health.TakeDamage(attackPoint);
        }
        Destroy(gameObject);
    }
}
