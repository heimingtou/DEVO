using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cursorCustom : MonoBehaviour
{
    public SpriteRenderer indicatorSprite;

    // Hàm đổi màu (Xanh/Đỏ)
    public void SetValid(bool isValid)
    {
        if (indicatorSprite != null)
        {
            // Xanh lá nếu OK, Đỏ nếu bị chặn. Alpha 0.5f để trong suốt
            indicatorSprite.color = isValid ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
        }
    }
    public void UpdateIndicatorSize(float scaleSize)
    {
        if (indicatorSprite != null)
        {
            // Scale theo kích thước tháp (Ví dụ tháp to gấp đôi thì vòng tròn cũng to gấp đôi)
            // Nhân thêm một chút (ví dụ 1.0f) để vòng tròn bao quanh vừa khít
            indicatorSprite.transform.localScale = new Vector3(scaleSize, scaleSize, 1);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        transform.position = mousePosition;
        
    }
}
