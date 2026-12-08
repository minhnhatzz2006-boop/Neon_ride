using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Vector2 movementInput;

    [SerializeField] private float speed = 5f;
    [SerializeField] private Rigidbody rb;


    

    // Gem
    [SerializeField] private GameObject pickUpPrefab;
    [SerializeField] private int numberOfGems = 8;
    [SerializeField] private GameObject vfxPrefab;

    void Start()
    {

        // Spawn Gem ngẫu nhiên
        SpawnGems();
    }

    void OnMove(InputValue value)
    {
        Vector2 inputVector = value.Get<Vector2>();
        movementInput = inputVector;
    }

    void Update()
    {

    }
     private void OnTriggerEnter(Collider other)
    {
        GameObject vfx = Instantiate(
        vfxPrefab,
        other.transform.position,
        Quaternion.identity
    );

        // Xóa VFX được tạo ra sau 2 giây
        Destroy(vfx, 2f);

        // Xóa Gem
        Destroy(other.gameObject);

        // Spawn Gem mới
        SpawnGems();
    }
    private void FixedUpdate()
    {
        rb.AddForce(
            new Vector3(movementInput.x, 0, movementInput.y) * speed
        );
    }

    // Spawn Gem ngẫu nhiên
    void SpawnGems()
    {
        for (int i = 0; i < numberOfGems; i++)
        {
            float x = Random.Range(-9f, 9f);
            float z = Random.Range(-9f, 9f);

            Vector3 spawnPosition = new Vector3(x, 0.5f, z);

            Instantiate(
                pickUpPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
    }
    
}