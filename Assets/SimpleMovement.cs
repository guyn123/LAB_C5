using UnityEngine;

public class SimpleMovement : MonoBehaviour
{
    // --- PHẦN 1: DI CHUYỂN (CODE CŨ CỦA BẠN) ---
    public float speed = 5f;
    private Rigidbody2D rb;
    private float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Lấy input từ phím mũi tên trái/phải hoặc A/D
        moveInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        // Di chuyển nhân vật bằng vật lý
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
    }

    // --- PHẦN 2: XỬ LÝ VA CHẠM (THÊM VÀO CHO LAB 2) ---

    // 1. Hàm này chạy khi đâm vào vật cứng (Ground, Wall...)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // In ra Console tên vật thể mình vừa đâm trúng
        Debug.Log("Va chạm CỨNG với: " + collision.gameObject.name);

        // (Tùy chọn) Đổi màu vật thể bị đâm trúng sang màu đỏ
        if (collision.gameObject.GetComponent<SpriteRenderer>())
        {
            collision.gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }

    // 2. Hàm này chạy khi đi xuyên qua vùng Trigger (Coin, Checkpoint...)
    private void OnTriggerEnter2D(Collider2D other)
    {
        // In ra Console tên vùng Trigger mình vừa đi qua
        Debug.Log("Đã đi vào vùng TRIGGER: " + other.gameObject.name);

        // (Tùy chọn) Xóa vật thể Trigger đi (giả lập ăn đồng xu)
        // Destroy(other.gameObject); 
    }
}