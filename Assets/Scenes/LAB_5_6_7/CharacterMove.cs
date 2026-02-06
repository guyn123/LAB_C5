using UnityEngine;

public class CharacterMove : MonoBehaviour
{
    // Tham chiếu đến CharacterController
    private CharacterController controller;

    public float tocDo = 5f;

    void Start()
    {
        // Lấy component CharacterController gắn trên người
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. Lấy input từ bàn phím
        float horizontal = Input.GetAxis("Horizontal"); // A/D hoặc Mũi tên Trái/Phải
        float vertical = Input.GetAxis("Vertical");     // W/S hoặc Mũi tên Lên/Xuống

        // 2. Tạo vector hướng di chuyển (chỉ di chuyển theo trục X và Z)
        Vector3 moveDirection = new Vector3(horizontal, 0, vertical);

        // 3. Di chuyển nhân vật
        // SimpleMove tự động tính toán trọng lực cho bạn
        controller.SimpleMove(moveDirection * tocDo);

        // (Tùy chọn) Xoay mặt nhân vật theo hướng đi
        if (moveDirection != Vector3.zero)
        {
            transform.forward = moveDirection;
        }
    }
}