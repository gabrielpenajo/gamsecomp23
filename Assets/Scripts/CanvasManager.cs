using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{

    [SerializeField] private GameObject prefab;
    GameObject hud;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnaAe()
    {
        GameObject prefabRef = Instantiate(prefab);
        prefabRef.transform.SetParent(transform, false);
    }
}
