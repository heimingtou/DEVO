using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class colliderForHero : MonoBehaviour
{
    public bool isSelect=false;
    public tower towerParent;
    // Start is called before the first frame update
    private void Awake()
    {
       // Debug.Log("khoi dong collider");
        isSelect = false;
    }
    public void OnMouseDown()
    {
        
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        GameObject parentObject = transform.parent.gameObject;
        HeroUIPopup.instance.SetPopup(parentObject); 
    }
   

    // Update is called once per frame
   
}
