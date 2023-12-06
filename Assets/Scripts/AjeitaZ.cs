using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AjeitaZ : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<string> tags = new List<string>
        {
            "DOer", "pegavel", "NPC", "Player"
        };
        List<GameObject> list;
        for (int i = 0; i < tags.Count; i++)
        {
            list = GameObject.FindGameObjectsWithTag(tags[i]).ToList<GameObject>();
            foreach (GameObject g in list)
            {
                g.transform.position = new Vector3(g.transform.position.x, g.transform.position.y, 0);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
