using UnityEngine;

public class TestCollision3D : MonoBehaviour
{
    // Biến để lưu màu gốc của vật thể mình vừa chạm vào
    private Color mauCu;

    // --- PHẦN 1: VA CHẠM CỨNG (COLLISION) ---

    private void OnCollisionEnter(Collision collision)
    {
        // 1. Lấy bộ phận tô màu (Renderer) của vật thể kia
        Renderer renderVatThe = collision.gameObject.GetComponent<Renderer>();

        if (renderVatThe != null) // Kiểm tra xem vật đó có màu không
        {
            // 2. Lưu lại màu hiện tại của nó vào biến 'mauCu'
            mauCu = renderVatThe.material.color;

            // 3. Đổi sang màu Đỏ
            renderVatThe.material.color = Color.red;
        }

        Debug.Log("Đâm vào: " + collision.gameObject.name);
    }

    // Hàm này tự động chạy khi 2 vật tách nhau ra (Hết va chạm)
    private void OnCollisionExit(Collision collision)
    {
        // 1. Lấy lại bộ phận tô màu
        Renderer renderVatThe = collision.gameObject.GetComponent<Renderer>();

        if (renderVatThe != null)
        {
            // 2. Trả lại màu cũ (đã lưu lúc chạm vào)
            renderVatThe.material.color = mauCu;
        }

        Debug.Log("Đã tách ra khỏi: " + collision.gameObject.name);
    }


    // --- PHẦN 2: VÙNG CẢM BIẾN (TRIGGER) ---

    private void OnTriggerEnter(Collider other)
    {
        Renderer renderVatThe = other.GetComponent<Renderer>();
        if (renderVatThe != null)
        {
            // Lưu màu & Đổi màu (Tương tự bên trên)
            mauCu = renderVatThe.material.color;
            renderVatThe.material.color = Color.green; // Ví dụ Trigger thì đổi màu Xanh
        }
        Debug.Log("Đi vào vùng: " + other.gameObject.name);
    }

    // Hàm này chạy khi đi ra khỏi vùng Trigger
    private void OnTriggerExit(Collider other)
    {
        Renderer renderVatThe = other.GetComponent<Renderer>();
        if (renderVatThe != null)
        {
            // Trả lại màu cũ
            renderVatThe.material.color = mauCu;
        }
        Debug.Log("Đã thoát khỏi vùng: " + other.gameObject.name);
    }
}