using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class tower : MonoBehaviour
{
    //doi tuong gan voi tower
    public GameObject bullet;
    public GameObject gun;
    public List<Sprite> updateRange= new List<Sprite>();
    public List<Transform> enemiesInRange = new List<Transform>();
   
    public Transform targetshoot;
    public GameObject circleRange;
    public float HpPlayer;
    // gia tri gan voi tower
    public float currentDamage;
    public float currentRange; // luu tam pham vi
    public float turnSpeed = 10f;
    public float currentCost; //luu tam gia tri price
    public float countdown = 1f;
    public int currentLevel = 0; // luu tam gia tri level
    public float time = 0;
    public HeroData data;
    public elementType element;
    public int idBullet;
    public void OnTriggerEnter2D(Collider2D other)
    {
       //if (other.CompareTag("enemy"))
       Enemy enemy= other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.OnEnemyDie += RemoveEnemy;
           enemiesInRange.Add(other.transform);
            //Debug.Log("da vao");
        }
    }
   public void OnTriggerExit2D(Collider2D other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemiesInRange.Remove(other.transform);
            //Debug.Log("da ra");
            enemy.OnEnemyDie -= RemoveEnemy;
        }
    }
    public void RemoveEnemy(Transform other)
    {
        enemiesInRange.Remove(other);
    }
    public  virtual void Awake()
    { 
        HpPlayer = data.MaxHp;
        currentCost = data.cost;
        currentDamage = data.Damage;
        currentRange = data.Range;
        currentLevel = data.Level;
        element= data.element;
        CircleCollider2D circle = GetComponent<CircleCollider2D>();
       
        countdown = data.countDown;
        element=data.element;
        float sizeOriginCircle = circleRange. GetComponent<SpriteRenderer>().sprite.bounds.size.x;
        float scaleParent = circleRange.transform.parent.transform.localScale.x;
        float scaleGrandparent = transform.localScale.x;
        float targetScale = currentRange ;/// (scaleGrandparent * scaleParent*sizeOriginCircle)
        circle.radius = data.Range;

        circleRange.transform.localScale = new Vector3(targetScale*2 , targetScale*2 , 1);

    }
    // Start is called before the first frame update
    public virtual void  Start()
    {
        
        //Debug.Log("sung hoat dong");
       
    }
    // Update is called once per frame
    public virtual void Update()
    {
        enemiesInRange.RemoveAll(e => e == null);
        if (enemiesInRange.Count > 0)
        {
            targetshoot = enemiesInRange[0].transform;
            LockOnTarget();
          //  Debug.Log("ban dan ngay");
            shoot();
          
        }
        time += Time.deltaTime;
    }
    public virtual void shoot()
    {
        if (time >= countdown)
        {
            //GameObject bulletVirtual = Instantiate(bullet, gun.transform.position, Quaternion.identity);
            bullet targetBullet = PoolingBulletManager.instance.GetBullet(idBullet);
            targetBullet.transform.position = gun.transform.position;
            targetBullet.target = targetshoot;
            targetBullet.damage = currentDamage;
            targetBullet.element = element;
            time = 0;
        }

    }
    public void LockOnTarget()
    {
        Vector3 dir = targetshoot.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // --- QUAN TRỌNG: CHỈNH HƯỚNG ---
        // Nếu ảnh súng của bạn vẽ hướng lên trên (dọc), hãy trừ 90 độ
        // angle = angle - 90; 

        // 4. Tạo góc quay mục tiêu (Chỉ xoay trục Z)
       

        // 5. Xoay từ từ (Lerp)
        transform.rotation = Quaternion.Euler(0, 0,angle-90);
    }
   
    
}
