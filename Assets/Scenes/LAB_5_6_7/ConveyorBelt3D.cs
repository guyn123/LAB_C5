using UnityEngine;

public class ConveyorBelt3D : MonoBehaviour
{
    public float speed = 2.0f; // Tốc độ băng chuyền
    public Vector3 direction = Vector3.forward; // Hướng đẩy (Z dương)

    // Hàm xử lý khi có vật thể chạm vào băng chuyền
    private void OnCollisionStay(Collision collision)
    {
        // Đẩy vật thể (Rigidbody) đi
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Di chuyển vị trí của vật theo hướng băng chuyền
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        }
    }
}