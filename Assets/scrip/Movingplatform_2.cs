
using UnityEngine;

public class Movingplatform_2 : MonoBehaviour
{
    public enum MoveDirection
    {
        Up,
        Down
    }

    [Header("Cài đặt di chuyển")]
    public float distance = 3f;
    public float speed = 2f;

    [Header("Hướng di chuyển")]
    public MoveDirection direction = MoveDirection.Up;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private bool isMoving = false;

    void Start()
    {
        startPosition = transform.position;

        if (direction == MoveDirection.Up)
        {
            targetPosition = startPosition + Vector3.up * distance;
        }
        else
        {
            targetPosition = startPosition + Vector3.down * distance;
        }
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isMoving = true;
        }
    }
}
