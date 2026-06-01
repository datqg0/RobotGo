# Nhân vật không đi theo Plane khi Plane di chuyển theo X/Z

## Nguyên nhân gốc rễ

> [!IMPORTANT]
> **CharacterController KHÔNG phải là Rigidbody** — nó hoàn toàn không bị ảnh hưởng bởi friction (ma sát) hay collision response từ vật thể khác.

### Phân tích chi tiết

Bạn đang sử dụng script [Updownobstacle.cs](file:///c:/Users/dat/My project (27)/Assets/script/Updownobstacle.cs) để cho plane qua lại:

```csharp
// Updownobstacle.cs - dòng 38-42
transform.position = Vector3.MoveTowards(
    transform.position,
    targetPos,
    speed * Time.deltaTime
);
```

Và nhân vật được điều khiển bởi [ThirdPersonController.cs](file:///c:/Users/dat/My project (27)/Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs) sử dụng **`CharacterController.Move()`** (dòng 274):

```csharp
// ThirdPersonController.cs - dòng 274-275
_controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) +
                 new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
```

**Vấn đề cốt lõi có 3 lớp:**

| # | Vấn đề | Giải thích |
|---|--------|------------|
| 1 | **CharacterController không dùng physics** | `CharacterController` không phải là `Rigidbody`. Nó không bị ảnh hưởng bởi lực ma sát từ plane. Khi plane di chuyển, nó "trượt" ra khỏi chân nhân vật mà không kéo nhân vật theo. |
| 2 | **`transform.position` thay đổi trực tiếp** | `Updownobstacle.cs` dùng `Vector3.MoveTowards` để thay đổi `transform.position` trực tiếp — điều này **bypass hoàn toàn hệ thống physics**. Ngay cả Rigidbody cũng sẽ không bị kéo theo. |
| 3 | **Không có cơ chế "platform parenting"** | `ThirdPersonController.Move()` chỉ tính toán vận tốc từ input người chơi + gravity. Không hề có dòng code nào cộng thêm vận tốc của platform vào. |

> [!NOTE]
> Đây là vấn đề rất phổ biến trong Unity. Tất cả game platformer đều phải xử lý riêng việc "moving platform" — Unity **không** tự động xử lý điều này.

---

## Kế hoạch giải quyết

Tôi sẽ dùng phương pháp **"Platform Velocity Injection"** — đây là cách chuẩn nhất cho CharacterController.

### Cách hoạt động

```mermaid
sequenceDiagram
    participant Plane as Plane (MovingPlatform)
    participant Player as Player (ThirdPersonController)
    
    Note over Plane: Mỗi frame tính deltaPosition
    Plane->>Plane: deltaPosition = currentPos - lastPos
    
    Player->>Plane: Kiểm tra đang đứng trên platform?
    Plane-->>Player: Có! Trả về deltaPosition
    
    Player->>Player: Move(inputMovement + deltaPosition)
    Note over Player: Nhân vật di chuyển theo plane ✅
```

---

### [NEW] [MovingPlatform.cs](file:///c:/Users/dat/My project (27)/Assets/script/MovingPlatform.cs)

Tạo script mới gắn vào **mỗi plane di chuyển**:

```csharp
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // Lưu vị trí frame trước để tính delta
    private Vector3 _lastPosition;
    
    // Delta position mỗi frame (các script khác có thể đọc)
    public Vector3 DeltaPosition { get; private set; }

    void Start()
    {
        _lastPosition = transform.position;
    }

    void LateUpdate()
    {
        // Tính khoảng di chuyển trong frame này
        DeltaPosition = transform.position - _lastPosition;
        _lastPosition = transform.position;
    }
}
```

> [!TIP]
> Dùng `LateUpdate()` để đảm bảo delta được tính **sau khi** `Updownobstacle.Update()` đã di chuyển plane xong.

---

### [MODIFY] [ThirdPersonController.cs](file:///c:/Users/dat/My project (27)/Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs)

Thêm logic detect platform + cộng platform delta vào `Move()`:

**Thêm biến mới** (sau dòng 110):
```diff
 private bool _hasAnimator;
+private MovingPlatform _currentPlatform;
 public static bool havegun = false;
```

**Thêm hàm detect platform** bằng raycast xuống dưới chân:
```diff
+private void CheckMovingPlatform()
+{
+    // Bắn ray xuống dưới chân nhân vật
+    Vector3 origin = transform.position + Vector3.up * 0.1f;
+    if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 
+                        GroundedRadius + GroundedOffset + 0.5f, GroundLayers))
+    {
+        _currentPlatform = hit.collider.GetComponentInParent<MovingPlatform>();
+    }
+    else
+    {
+        _currentPlatform = null;
+    }
+}
```

**Sửa hàm `Move()`** — thêm platform delta vào lệnh `_controller.Move()` (dòng 274):
```diff
+// Tính platform movement
+Vector3 platformDelta = Vector3.zero;
+if (_currentPlatform != null)
+{
+    platformDelta = _currentPlatform.DeltaPosition;
+}
+
 // move the player
-_controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) +
-                 new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
+_controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) +
+                 new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime +
+                 platformDelta);
```

**Gọi `CheckMovingPlatform()` trong `Update()`** (dòng 163):
```diff
 JumpAndGravity();
 GroundedCheck();
+CheckMovingPlatform();
 Move();
```

---

## Hướng dẫn setup trong Unity

Sau khi code xong, bạn cần:

1. **Gắn script `MovingPlatform`** vào mỗi GameObject plane đang di chuyển (cùng object đã gắn `Updownobstacle`)
2. **Đảm bảo plane có Collider** (BoxCollider hoặc MeshCollider) — cần thiết để raycast detect được
3. **Đảm bảo plane nằm trong `GroundLayers`** — LayerMask mà `ThirdPersonController` dùng để check ground

> [!WARNING]
> Nếu plane của bạn không nằm trong GroundLayers, raycast sẽ không phát hiện được platform. Hãy kiểm tra Layer của plane trong Inspector và đảm bảo nó được tick trong `GroundLayers`.

---

## Verification Plan

### Automated Tests
- Build project trong Unity để đảm bảo không có lỗi compile

### Manual Verification
- Đặt nhân vật lên plane đang di chuyển theo X → nhân vật phải di chuyển theo
- Đặt nhân vật lên plane đang di chuyển theo Z → nhân vật phải di chuyển theo
- Nhân vật vẫn có thể di chuyển bình thường (WASD) khi đứng trên platform
- Nhân vật không bị ảnh hưởng khi rời khỏi platform
