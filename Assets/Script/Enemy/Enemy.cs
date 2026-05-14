using FluffyUnderware.Curvy.Controllers;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Tạo một sự kiện khi chết
    public System.Action<Transform> OnEnemyDie;
    // Start is called before the first frame update
    public float hp;
    public float maxhp;
    public float damage=2;
    public float cost;
    public elementType  element;
   // public enemyType enemyType;
    //public float speed;
    public GameObject blood;
    float x;
    public int idexplore;
    public int levelEnemy;
    //public int id;// id trong pooling
    void Start()
    {
        hp = maxhp;
        x = blood.transform.localScale.x;
    }

    // Update is called once per frame
   
    public void changeSpeed()
    {
        
        StartCoroutine(FreezeRoutine(5, 0.1f));
    }
    IEnumerator FreezeRoutine(float duration, float slowSpeed)
    {
        GameObject parent = transform.parent.gameObject;
        SplineController controler = parent.GetComponent<SplineController>();
        EnemyContaint parentScript=parent.GetComponent<EnemyContaint>();
        // Giảm tốc độ (0 = đứng im, 0.1 = rất chậm)
        controler.Speed = slowSpeed;

        // --- Chỗ này bạn có thể Instantiate cái Epic Toon FX băng tuyết ---

        // Đợi hết thời gian đóng băng
        yield return new WaitForSeconds(duration);

        // 3. Trả lại tốc độ cũ
        controler.Speed = parentScript.speed ;
    }
    public void ChangeSpeed( float speed)
    {
        GameObject parent = transform.parent.gameObject;
        SplineController controler = parent.GetComponent<SplineController>();
        // Giảm tốc độ (0 = đứng im, 0.1 = rất chậm)
        controler.Speed = speed;
    }
    public void takeDamage(float damage)
    {
        //Debug.Log(damage);
        hp = hp - damage ;
        float Decrease = blood.transform.localScale.x - (damage / (maxhp * x));

        if (Decrease >= 0)
        { blood.transform.localScale = new Vector3(Decrease, blood.transform.localScale.y, blood.transform.localScale.z); }
        else
        {
            blood.transform.localScale = new Vector3(0, blood.transform.localScale.y, blood.transform.localScale.z);
        }
        if (hp <= 0)
        {
            gameManager.instance.changeCost(cost);
            die(); 
        }
        
    }
    public void die()
    {

        //Instantiate(explore,transform.position,Quaternion.identity);
        PoolingVFX.instance.getVfx(idexplore,transform.position);
        SplineController controller = GetComponentInParent<SplineController>();
        if (controller != null)
        {
            controller.Stop(); // Dừng di chuyển ngay lập tức
        }
        hp = maxhp;
        blood.transform.localScale = new Vector3(x, blood.transform.localScale.y, blood.transform.localScale.z);

        EnemyContaint parent = transform.parent.GetComponent<EnemyContaint>();
        OnEnemyDie?.Invoke(this.transform);
        poolManager.instance.ReturnEnemy(parent);
        spawnEnemyManager.instance.RemoveEnemy();
       
    }
}
