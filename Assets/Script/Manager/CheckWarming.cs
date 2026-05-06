using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckWarming : MonoBehaviour
{
    public List<Transform> enemiesInRange = new List<Transform>();
    public UnityEngine.UI.Image warming;
    public void OnTriggerEnter2D(Collider2D other)
    {
        //if (other.CompareTag("enemy"))
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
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
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (enemiesInRange.Count > 0)
        {
            warming.gameObject.SetActive(true);
        }
        else
        {
            warming.gameObject.SetActive(false);
        }
    }
}
