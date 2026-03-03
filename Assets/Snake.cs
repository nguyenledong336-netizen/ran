using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Snake : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject bodyPrefab;

    private Vector2 direction = Vector2.right;
    private List<Transform> bodyParts = new List<Transform>();
    private Vector2 lastPosition;

    // Biến giới hạn màn hình
    private float screenLeft, screenRight, screenTop, screenBottom;

    void Start()
    {
        Camera cam = Camera.main;

        screenTop = cam.orthographicSize;
        screenBottom = -screenTop;
        screenRight = screenTop * cam.aspect;
        screenLeft = -screenRight;
    }

    void Update()
    {
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && direction != Vector2.down)
            direction = Vector2.up;

        if (Keyboard.current.downArrowKey.wasPressedThisFrame && direction != Vector2.up)
            direction = Vector2.down;

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame && direction != Vector2.right)
            direction = Vector2.left;

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame && direction != Vector2.left)
            direction = Vector2.right;
    }

    void FixedUpdate()
    {
        lastPosition = transform.position;

        transform.Translate(direction * moveSpeed * Time.fixedDeltaTime);

        WrapScreen(); // 👈 thêm dòng này

        MoveBody();
    }

    void WrapScreen()
    {
        Vector3 pos = transform.position;

        if (pos.x > screenRight)
            pos.x = screenLeft;
        else if (pos.x < screenLeft)
            pos.x = screenRight;

        if (pos.y > screenTop)
            pos.y = screenBottom;
        else if (pos.y < screenBottom)
            pos.y = screenTop;

        transform.position = pos;
    }

    void MoveBody()
    {
        for (int i = 0; i < bodyParts.Count; i++)
        {
            Vector2 temp = bodyParts[i].position;
            bodyParts[i].position = lastPosition;
            lastPosition = temp;
        }
    }

    void Grow()
    {
        GameObject newPart = Instantiate(bodyPrefab, lastPosition, Quaternion.identity);
        bodyParts.Add(newPart.transform);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Food"))
        {
            Grow();

            collision.transform.position = new Vector2(
                Random.Range(screenLeft, screenRight),
                Random.Range(screenBottom, screenTop)
            );
        }
    }
}