using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public float speed;

    public float xRange = 10;

    public GameObject projectilePrefab;

    private float horizontalInput;

    private InputAction moveAction;

    private InputAction shootAction;
    public float minZ;
    public float maxZ;

    public float fireDelay = 0.2f; 
    private float nextFireTime = 0f;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");


        
    }
    void Start()
    {
        // ระยะห่างระหว่าง player กับกล้อง (แกน Z)
        //float zDistance = transform.position.z - Camera.main.transform.position.z;

        //// ขอบซ้ายและขอบขวาของกล้องในโลก
        //Vector3 leftEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, zDistance));
        //Vector3 rightEdge = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, zDistance));
        float halfWidth = Camera.main.orthographicSize ;

        minZ = Camera.main.transform.position.x - halfWidth;
        maxZ = Camera.main.transform.position.x + halfWidth;

    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = moveAction.ReadValue<Vector2>().y;
        transform.Translate(horizontalInput * speed * Time.deltaTime * Vector3.right);

        //if (transform.position.x < -xRange)
        //{
        //    transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        //}
        //if (transform.position.x > xRange)
        //{
        //    transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        //}
        Vector3 pos = transform.position;
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
        if (shootAction.IsPressed() && Time.time >= nextFireTime)
        {
            //Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation * Quaternion.Euler(0,90,0));
            nextFireTime = Time.time + fireDelay;
        }
        
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(transform.position.x, transform.position.y, minZ), new Vector3(transform.position.x, transform.position.y, maxZ));
    }
}
