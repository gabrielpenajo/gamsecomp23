using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] BoxCollider2D boxCollider2D;
    List<GameObject> triggered = new List<GameObject>();
    GameObject hold;
    [SerializeField] float pickupDelay;
    float pickupTimer = 0f;
    [SerializeField] private AudioSource pickSoundEffect;

    float action;
    void Start()
    {
        
    }

    private void FixedUpdate()
    {
        if (pickupTimer < pickupDelay)
        {
            pickupTimer += Time.fixedDeltaTime;
        }
      
    }

    // Update is called once per frame
    void Update()
    {
        action = Input.GetAxis("Submit");

        if (action > 0 && pickupTimer >= pickupDelay)
        {
            
            triggered.Sort((x, y) => x.transform.position.x.CompareTo(y.transform.position.x));
            if (hold == null && triggered.Count > 0)
            {
                pickupTimer = 0f;
                while (triggered.Count > 0 && VerifyCollision(triggered[0].GetComponent<Collider2D>(), boxCollider2D) == false)
                {
                    triggered.RemoveAt(0);
                    if (triggered.Count == 0)
                    {
                        return;
                    }
                }
                hold = triggered[0];
                triggered.RemoveAt(0);
                hold.transform.parent = this.transform;
                hold.transform.position = this.transform.position;
                hold.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                hold.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                hold.GetComponent<Rigidbody2D>().angularVelocity = 0;
                hold.GetComponent<Rigidbody2D>().freezeRotation = true;
                hold.GetComponent<Pegavel>().UnDo();
                pickSoundEffect.Play();

            }
            else
            {
                if (hold != null)
                {
                    pickupTimer = 0f;
                    hold.transform.parent = null;
                    hold.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
                    Collider2D holdColl = hold.GetComponent<Collider2D>();
                    holdColl.enabled = true;
                    if (!triggered.Contains(hold) && VerifyCollision(boxCollider2D, holdColl))
                    {
                        triggered.Add(hold);
                    } else if (triggered.Contains(hold) && !VerifyCollision(boxCollider2D, holdColl))
                    {
                        triggered.Remove(hold);
                    }
                    hold.GetComponent<Pegavel>().Search();
                    hold = null;
                }
            }

        }
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "pegavel" && !triggered.Contains(collision.gameObject))
        {
            triggered.Add(collision.gameObject);
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        Debug.Log(collision.gameObject.tag);

        if (collision.gameObject.tag == "pegavel" && triggered.Contains(collision.gameObject))
        {
            
            triggered.Remove(collision.gameObject);

        }
    }

    bool VerifyCollision(Collider2D collider1, Collider2D collider2)
    {
        Debug.Log(collider1.bounds.Intersects(collider2.bounds));
        return collider1.bounds.Intersects(collider2.bounds);
    }
}
