using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightBullet : bullet 
{
    // Start is called before the first frame update
    public override void Shoot()
    {
        Vector3 dir = target.transform.position - transform.position;

        // Tính khoảng cách đạn sẽ bay trong khung hình này
        float distanceThisFrame = speed * Time.deltaTime;

        // 3. Kiểm tra va chạm (Hit Detection)
        // Nếu khoảng cách đến địch nhỏ hơn khoảng cách sắp bay -> Coi như đã trún

        // 4. Di chuyển đạn
        // Normalize: Để giữ hướng nhưng độ dài vector = 1, giúp tốc độ ổn định
        transform.Translate(dir.normalized * distanceThisFrame, Space.World);

        // 5. Xoay đạn hướng đầu về phía mục tiêu (Nhìn cho thật)
        float angle = (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg)+90f;

        // Áp dụng góc xoay vào trục Z (trục xoay của 2D)
        // Lưu ý: Nếu sprite đạn của bạn vẽ hướng lên trên thì có thể cần trừ đi 90 độ (angle - 90)
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);
    }
}
