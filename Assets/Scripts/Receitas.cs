using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Receitas : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called before the first frame update

    [SerializeField] GameObject receitas; 

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        receitas.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        receitas.SetActive(false);
    }
}
