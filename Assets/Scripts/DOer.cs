using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
        if (current == null)
        {
            current = pegavel;
            MovePegavelToDoer();
            StartDoing();
            return true;
        }
        else
        {
            return false;
        }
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
        current.transform.position = spawn.transform.position;
        current.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        current.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        current.GetComponent<Rigidbody2D>().angularVelocity = 0;
        current.GetComponent<Rigidbody2D>().freezeRotation = true;
    }

    public void ReleasePegavel()
    {
        current = null;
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
            if (progress >= 1)
            {
                doing = false;
                List<RecipeController.Items> currentItemType = new List<RecipeController.Items>();
                currentItemType.Add(current.getItemType());
                RecipeController.Items craftedItem = RecipeController.rController.CraftFromDoer(
                    doerType, currentItemType)[0];
                current.setItemType(craftedItem);
                progressBar.setVisibility(false);
            }
        }
    }
}
