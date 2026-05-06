//using UnityEngine;
//using UnityEngine.InputSystem;

//public class cameraDrag : MonoBehaviour
//{
//    private Vector3 _dragOrigin;
//    private Camera _camera;
//    private bool _isDragging;

//    [Header("Giới hạn Map")]
//    public SpriteRenderer mapRenderer; // Kéo cái hình nền Map của bạn vào đây
//    private float minX, maxX, minY, maxY;

//    private void Awake()
//    {
//        _camera = Camera.main;
//    }

//    private void Start()
//    {
//        // Nếu đã gán Map, tính toán giới hạn ngay từ đầu
//        if (mapRenderer != null)
//        {
//            CalculateMapBounds();
//        }
//    }

//    public void OnDrag(InputAction.CallbackContext ctx)
//    {
//        if (ctx.started)
//        {
//            _isDragging = true;
//            _dragOrigin = GetMousePosition();
//        }

//        if (ctx.canceled)
//        {
//            _isDragging = false;
//        }
//    }

//    private void LateUpdate()
//    {
//        if (_isDragging)
//        {
//            Vector3 currentPos = GetMousePosition();
//            Vector3 difference = _dragOrigin - currentPos;

//            // 1. Tính vị trí dự kiến
//            Vector3 targetPosition = transform.position + difference;

//            // 2. Nếu có Map, thực hiện kẹp (Clamp) vị trí lại
//            if (mapRenderer != null)
//            {
//                // Tính chiều cao và chiều rộng hiện tại của Camera (phòng trường hợp Zoom)
//                float camHeight = _camera.orthographicSize;
//                float camWidth = _camera.orthographicSize * _camera.aspect;

//                // Tính toán giới hạn dựa trên kích thước Map TRỪ ĐI kích thước Camera
//                // Để mép Camera không bao giờ nhìn ra ngoài Map
//                float clampedMinX = minX + camWidth;
//                float clampedMaxX = maxX - camWidth;
//                float clampedMinY = minY + camHeight;
//                float clampedMaxY = maxY - camHeight;

//                // Kẹp giá trị X và Y
//                targetPosition.x = Mathf.Clamp(targetPosition.x, clampedMinX, clampedMaxX);
//                targetPosition.y = Mathf.Clamp(targetPosition.y, clampedMinY, clampedMaxY);
//            }

//            // 3. Gán vị trí mới
//            transform.position = targetPosition;
//        }
//    }

//    private Vector3 GetMousePosition()
//    {
//        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
//        float zDistance = Mathf.Abs(transform.position.z);
//        return _camera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, zDistance));
//    }

//    // Hàm lấy kích thước thật của Map
//    private void CalculateMapBounds()
//    {
//        // Lấy giới hạn của Sprite Renderer (Background)
//        minX = mapRenderer.bounds.min.x;
//        maxX = mapRenderer.bounds.max.x;
//        minY = mapRenderer.bounds.min.y;
//        maxY = mapRenderer.bounds.max.y;
//    }
//}
using UnityEngine;

public class cameraDrag : MonoBehaviour
{
    private Vector3 _dragOrigin;
    private Camera _camera;
    private bool _isDragging;

    [Header("Giới hạn Map")]
    public SpriteRenderer mapRenderer;
    private float minX, maxX, minY, maxY;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Start()
    {
        if (mapRenderer != null)
        {
            CalculateMapBounds();
        }
    }

    private void Update()
    {
        // Trên điện thoại, Input.GetMouseButton(0) tự động nhận diện 1 ngón tay chạm
        if (Input.GetMouseButtonDown(0))
        {
            _isDragging = true;
            _dragOrigin = GetWorldPosition();
        }

        if (Input.GetMouseButtonUp(0))
        {
            _isDragging = false;
        }
    }

    private void LateUpdate()
    {
        if (_isDragging)
        {
            Vector3 currentPos = GetWorldPosition();
            Vector3 difference = _dragOrigin - currentPos;

            Vector3 targetPosition = transform.position + difference;

            if (mapRenderer != null)
            {
                float camHeight = _camera.orthographicSize;
                float camWidth = _camera.orthographicSize * _camera.aspect;

                // Kẹp vị trí lại để camera không ra ngoài map
                targetPosition.x = Mathf.Clamp(targetPosition.x, minX + camWidth, maxX - camWidth);
                targetPosition.y = Mathf.Clamp(targetPosition.y, minY + camHeight, maxY - camHeight);
            }

            transform.position = targetPosition;
        }
    }

    private Vector3 GetWorldPosition()
    {
        // Dùng Input.mousePosition của hệ thống cũ
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(transform.position.z);
        return _camera.ScreenToWorldPoint(mousePos);
    }

    private void CalculateMapBounds()
    {
        minX = mapRenderer.bounds.min.x;
        maxX = mapRenderer.bounds.max.x;
        minY = mapRenderer.bounds.min.y;
        maxY = mapRenderer.bounds.max.y;
    }
}