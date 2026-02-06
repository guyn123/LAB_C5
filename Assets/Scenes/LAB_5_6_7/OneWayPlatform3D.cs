using UnityEngine;

public class OneWayPlatform3D : MonoBehaviour
{
    private Collider platformCollider;
    private Collider playerCollider;
    private Transform playerTransform;

    [Header("Tinh chỉnh độ nhạy")]
    // Khoảng cách an toàn để tránh bị kẹt (nên để 0.1 - 0.3)
    public float detectionOffset = 0.2f;

    void Start()
    {
        platformCollider = GetComponent<Collider>();

        // Tìm nhân vật an toàn hơn
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerCollider = playerObj.GetComponent<Collider>();
        }
        else
        {
            Debug.LogError("LỖI: Không tìm thấy Player! Hãy nhớ gắn Tag 'Player' cho nhân vật.");
        }
    }

    void Update()
    {
        if (playerTransform == null || playerCollider == null) return;

        // 1. Tính toán vị trí CHÂN nhân vật (Giả sử pivot nằm ở giữa Capsule)
        // Bounds.min.y chính là điểm thấp nhất của nhân vật (bàn chân)
        float playerFeetY = playerCollider.bounds.min.y;

        // 2. Tính toán vị trí MẶT TRÊN của sàn
        // Bounds.max.y là điểm cao nhất của cái sàn
        float platformTopY = platformCollider.bounds.max.y;

        // 3. SO SÁNH:
        // Nếu Chân nhân vật cao hơn Mặt sàn (cộng thêm chút xíu offset để chắc chắn)
        // Thì bật va chạm (thành đất cứng).
        // Ngược lại (đang ở dưới hoặc đang nhảy lên ngang hông) -> Tắt va chạm (đi xuyên).

        if (playerFeetY > platformTopY - detectionOffset)
        {
            // Cho phép va chạm (Đứng lên được)
            Physics.IgnoreCollision(playerCollider, platformCollider, false);
        }
        else
        {
            // Bỏ qua va chạm (Đi xuyên qua)
            Physics.IgnoreCollision(playerCollider, platformCollider, true);
        }
    }
}