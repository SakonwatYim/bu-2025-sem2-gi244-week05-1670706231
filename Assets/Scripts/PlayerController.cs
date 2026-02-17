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
    private float minX;
    private float maxX;

    public float fireDelay = 0.1f; 
    private float nextFireTime = 0f;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");
        
        
        //float halfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        //minX = Camera.main.transform.position.x - halfWidth;
        //maxX = Camera.main.transform.position.x + halfWidth;
    }
    void Start()
    {
        // ระยะห่างระหว่าง player กับกล้อง (แกน Z)
        float zDistance = transform.position.z - Camera.main.transform.position.z;

        // ขอบซ้ายและขอบขวาของกล้องในโลก
        Vector3 leftEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, zDistance));
        Vector3 rightEdge = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, zDistance));

        minX = leftEdge.x;
        maxX = rightEdge.x;
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = moveAction.ReadValue<Vector2>().x;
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
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
        if (shootAction.IsPressed() && Time.time >= nextFireTime)
        {
            //Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
            nextFireTime = Time.time + fireDelay;
        }
        
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, transform.position.y, transform.position.z), new Vector3(maxX, transform.position.y, transform.position.z));
    }
}
