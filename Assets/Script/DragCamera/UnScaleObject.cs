using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnScaleObject : MonoBehaviour
{
    // Start is called before the first frame update
    void OnEnable()
    {
        FixScale();
    }

    void FixScale()
    {
        // Đảm bảo đối tượng có cha/ông nội
        if (transform.parent != null)
        {
            // Reset localScale về 1 trước khi tính toán
            transform.localScale = Vector3.one;

            // Lấy lossyScale (tổng scale từ tất cả các cấp trên)
            Vector3 globalScale = transform.lossyScale;

            // Nghịch đảo lại để vật thể luôn có kích thước thực là (1,1,1)
            transform.localScale = new Vector3(
               ( 1.0f / globalScale.x)/2,
                (1.0f / globalScale.y)/2,
                1.0f / globalScale.z
            );
        }
    }


}
