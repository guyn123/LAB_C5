using UnityEngine;

public class PlayerController_Final : MonoBehaviour
{
    private CharacterController controller;
    public float speed = 6f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    public float pushPower = 2.0f; // Lực đẩy thùng hàng

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. Kiểm tra chạm đất
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Reset trọng lực khi đứng trên đất
        }

        // 2. Di chuyển
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        // 3. Nhảy (Space)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 4. Áp dụng trọng lực
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // --- HÀM QUAN TRỌNG: GIÚP ĐẨY VẬT THỂ RIGIDBODY ---
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;

        // Nếu vật không có Rigidbody hoặc đang bị khóa (IsKinematic) thì bỏ qua
        if (body == null || body.isKinematic) return;

        // Không đẩy vật ở dưới chân (khi đang đứng lên nó)
        if (hit.moveDirection.y < -0.3f) return;

        // Tính hướng đẩy (chỉ đẩy theo phương ngang)
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Áp dụng lực đẩy
        body.velocity = pushDir * pushPower;
    }
}