using UnityEngine;

public class PushBall : MonoBehaviour
{
    public float lucDay = 5f; // Lực đẩy
    private Rigidbody rb;

    // Biến lưu hướng di chuyển
    float moveX;
    float moveZ;

    void Start()
    {
        // Lấy Rigidbody 3D
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Lấy input (Phím mũi tên hoặc WASD)
        moveX = Input.GetAxis("Horizontal"); // Trái/Phải
        moveZ = Input.GetAxis("Vertical");   // Lên/Xuống (trong 3D là Tiến/Lùi)
    }

    void FixedUpdate()
    {
        // Tạo vector hướng lực (Trục Y để bằng 0 để không bay lên trời)
        Vector3 forceDirection = new Vector3(moveX, 0, moveZ);

        // Dùng AddForce để đẩy vật thể đi
        // ForceMode.Force: Đẩy liên tục (giống động cơ xe)
        // ForceMode.Impulse: Đẩy tức thì (giống búng tay - dùng cho nhảy)
        rb.AddForce(forceDirection * lucDay, ForceMode.Force);
    }
}