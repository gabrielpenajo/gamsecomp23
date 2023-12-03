using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static RecipeController;

public class SpriteLoader : MonoBehaviour
{
    // Start is called before the first frame update
    Pegavel pegavel;
    [SerializeField]  public Items item;
    [SerializeField]  SpriteRenderer spriteRenderer;
    [SerializeField]  UnityEngine.UI.Image imageRenderer;

    static Sprite[] sprites;

    ItemInfo itemInfo;
    void Start()
    {
        if (sprites == null)
            sprites = Resources.LoadAll<Sprite>("Sprites");
        if (spriteRenderer == null)
        {
            try
            {
                spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            }
            catch (System.Exception)
            {
                spriteRenderer = null;
            }
        }
        if (imageRenderer == null)
        {
            try
            {
                imageRenderer = gameObject.GetComponent<UnityEngine.UI.Image>();
            }
            catch (System.Exception)
            {
                imageRenderer = null;
            }
        }

        if (spriteRenderer == null && imageRenderer == null)
        {
            Debug.Log("SpriteRenderer and ImageRenderer are null");
        } else if (spriteRenderer != null)
        {
            LoadSprite();
        } else if (imageRenderer != null)
        {
            LoadImage();
        }
       
    }


    public void LoadImage()
    {
        itemInfo = ItemInfo.GetItemInfo(item);
        Sprite[] loadedSprites = sprites;//Resources.LoadAll<Sprite>(itemInfo.filePath);
        if (loadedSprites.Length != 0)
        {
            for (int i = 0; i < loadedSprites.Length; i++)
            {
                if (loadedSprites[i].name == itemInfo.spriteName)
                {
                    imageRenderer.sprite = loadedSprites[i];
                    break;
                }
                else
                {
                }
            }
        }
        imageRenderer.color = itemInfo.color;
    }

    public void LoadSprite()
    {   

        pegavel = gameObject.GetComponent<Pegavel>();
        itemInfo = ItemInfo.GetItemInfo(pegavel.itemType);

        Sprite[] loadedSprites = sprites;//Resources.LoadAll<Sprite>(itemInfo.filePath);
        if (loadedSprites.Length != 0)
        {
            for (int i = 0; i < loadedSprites.Length; i++)
            {
                if (loadedSprites[i].name == itemInfo.spriteName)
                {
                    spriteRenderer.sprite = loadedSprites[i];
                    break;
                }
                else
                {
                }
            }
        }
        spriteRenderer.color = itemInfo.color;
    }

    // Update is called once per frame
    void Update()
    {

    }



}