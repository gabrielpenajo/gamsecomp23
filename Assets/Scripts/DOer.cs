using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static RecipeController;

public class DOer : MonoBehaviour
{
    // Start is called before the first frame update
    Pegavel current;
    [SerializeField] GameObject spawn;
    [SerializeField] RecipeController.Doers doerType;
        
    [SerializeField] float timeToExecute;
    [SerializeField] GameObject progressBarObj;
    
    ProgressBar progressBar;

    float timeElapsed;
    float progress;
    bool doing;
    
    public bool Do(Pegavel pegavel)
    {
        if (pegavel.gameObject.activeSelf == false)
        {
            return false;
        }

        if (current == null)
        {
            if (CanDo(pegavel))
            {
                current = pegavel;
                MovePegavelToDoer();
                List<Items> result = Simulate();
                if (result != null)
                {
                    if (result.Count > 0 && result[0] == current.itemType)
                    {
                        return true;
                    } else
                    {
                        StartDoing();
                    }

                }
                return true;
            }
            // There is nothing we can do
        } else
        {
            //insta craft + merge
            if (CanDo(pegavel))
            {
                ResetDoing();
                List<Items> result = Simulate(pegavel);
                pegavel.gameObject.SetActive(false);

                if (result.Count == 0)
                {
                    // Caso da lixeira
                    current.gameObject.SetActive(false);
                    current = null;
                    return true;
                }
                current.itemType = result[0];
                current.LoadSprite();


                result = Simulate();
                if (result != null)
                {
                    if (result.Count > 0 && result[0] == current.itemType)
                    {
                        return true;
                    }
                    else
                    {
                        StartDoing();
                    }
                    return true;
                }

            }
        }
        return false;
    }

    List<Items> Simulate(Pegavel pegavel = null)
    {
       
        List<Items> items = new List<Items>();

        if (pegavel != null)
        {
            items.Add(pegavel.itemType);
        }

        if (current != null)
        {
            items.Add(current.itemType);
        }
        if (RecipeController.rController == null)
        {
        }
        return RecipeController.rController.CraftFromDoer(doerType, items);
    }

    public bool CanDo(Pegavel pegavel)
    {
        List<Items> result = Simulate(pegavel);

        if (result != null)
        {
            return true;
        }
        return false;
    }
    void StartDoing()
    {
        doing = true;
        timeElapsed = 0;
        progress = 0;
        progressBar.setVisibility(true);
    }

    void MovePegavelToDoer()
    {
        current.transform.parent = spawn.transform;
        current.transform.position = 1*spawn.transform.position;
        current.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        current.GetComponent<Rigidbody2D>().angularVelocity = 0;
        current.GetComponent<Rigidbody2D>().freezeRotation = true;
    }

    public void ReleasePegavel()
    {
        current = null;
        ResetDoing();

    }

    void Start()
    {
        progressBar = progressBarObj.GetComponent<ProgressBar>();
        progressBar.setVisibility(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (doing)
        {
            timeElapsed += Time.deltaTime;
            progress = timeElapsed / timeToExecute;
            progressBar.setProgress(System.Math.Min(progress*100, 100));


            // Finished
            if (progress >= 1)
            {
                ResetDoing();
                List<Items> result = Simulate();
                if (result.Count == 0)
                {
                    // Caso da lixeira
                    current.gameObject.SetActive(false);
                    current = null;

                }
                else
                {
                    current.itemType = result[0];
                    current.LoadSprite();
                    result = Simulate();
                    if (result != null && ((result.Count != 0 && result[0] != current.itemType)
                        || result.Count == 0))
                    {

                        StartDoing();

                    }
                }
                

            }
        }
    }

    void ResetDoing()
    {
        doing = false;
        progressBar.setVisibility(false);
        progress = 0;
        timeElapsed = 0;
    }
}
