using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scalebackground : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
        
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null) return;

            // 1. Lấy kích thước gốc của Sprite (tính bằng Unit)
            float spriteWidth = sr.sprite.bounds.size.x;

            // 2. Tính toán chiều rộng màn hình trong World Space
            float worldScreenHeight = Camera.main.orthographicSize * 2.0f;
            float worldScreenWidth = worldScreenHeight / Screen.height * Screen.width;

            // 3. Tính tỉ lệ scale dựa trên chiều rộng
            float scaleFactor = worldScreenWidth / spriteWidth;

            // 4. Áp dụng đồng nhất cho cả X và Y để không bị méo hình
            // Hoặc nếu bạn muốn Y giữ nguyên scale gốc của nó thì dùng: 
            // transform.localScale = new Vector3(scaleFactor, transform.localScale.y, 1);

            transform.localScale = new Vector3(scaleFactor, scaleFactor, 3);
        
    }

   
}
