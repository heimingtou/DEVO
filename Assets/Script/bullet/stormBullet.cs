using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class stormBullet :bullet
{
    public GameObject gun;
    public float countTime = 0;
    private float idleTimer = 0; // Thời gian chờ khi không có mục tiêu
    private const float deactivateDelay = 0.5f; // Độ trễ 0.5s

    public override void Update()
    {
        // Kiểm tra mục tiêu hiện tại còn sống/hiển thị không
        if (target != null && target.gameObject.activeInHierarchy)
        {
            idleTimer = 0; // Reset timer vì vẫn còn mục tiêu
            Shoot();
        }
        else
        {
            target = null;
            // Nếu mất mục tiêu, bắt đầu đếm ngược 0.5s
            idleTimer += Time.deltaTime;
            if (idleTimer >= deactivateDelay)
            {
                
                gameObject.SetActive(false);
                idleTimer = 0;
            }
        }
    }
    public override void Shoot()
    {
        if (target == null || !gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
        }
        else
        {
            Enemy enemy = target.GetComponent<Enemy>();
            if (enemy != null)
            {
                countTime+= Time.deltaTime;
                if(countTime>0.1f)
                {
                    float multiplier = elementManager.instance.calMultiplier(element, enemy.element);
                   // Debug.Log("Take Damage");
                    enemy.takeDamage(damage * multiplier);
                   // Debug.Log("nhan damage " + damage * multiplier);
                   // Debug.Log("mau enemy con " + enemy.hp);
                    countTime = 0;
                }
                
            }
        }
    }
}
