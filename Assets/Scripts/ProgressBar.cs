using UnityEngine;

public class ProgressBar : MonoBehaviour
{
    public GameObject progressBar; // O objeto retângulo branco
    public float margin = 0.1f;    // Margem para a borda da barra de progresso (em porcentagem)
    [Range(0f, 100f)]
    public float progress = 50f;   // Porcentagem de preenchimento da barra

    public Sprite sprite; // Adicione o sprite desejado no Unity Editor
    GameObject progressRect;
    SpriteRenderer spriteRenderer;

    private void Start()
    {
        progressBar = gameObject;
        progressRect = new GameObject("ProgressBarFill");
        progressRect.transform.SetParent(progressBar.transform);
        progressRect.transform.localScale = Vector3.one;

        spriteRenderer = progressRect.AddComponent<SpriteRenderer>();
        AtualizarBarraDeProgresso();
    }

    public void setVisibility(bool visible)
    {
        progressBar.GetComponent<SpriteRenderer>().enabled = visible;
        spriteRenderer.enabled = visible;
    }


    public void setProgress(float progress)
    {
        this.progress = progress;
        AtualizarBarraDeProgresso();
    }



    // Método para atualizar a barra de progresso
    private void AtualizarBarraDeProgresso()
    {
        if (progressBar == null)
        {
            Debug.LogError("Objeto de barra de progresso não atribuído.");
            return;
        }

        Sprite backSprite = progressBar.GetComponent<SpriteRenderer>().sprite;

        spriteRenderer.sprite = sprite; // Atribua o sprite desejado no Unity Editor
        spriteRenderer.color = Color.green; // Pode ser alterada para a cor desejada

        float backX = backSprite.bounds.extents.x;
        float backY = backSprite.bounds.extents.y;
        float localX = spriteRenderer.sprite.bounds.extents.x;
        float localY = spriteRenderer.sprite.bounds.extents.y;
        float marginY = backY * margin;
        float marginX = backX * margin;

        float scaleX = ((backX - 2 * marginX) / localX) * progress / 100;
        float scaleY = ((backY - 2 * marginY) / localY);

        progressRect.transform.localScale = new Vector3(scaleX, scaleY, 1f);
        Debug.Log((scaleX / 2 - backX / 2));
        Debug.Log("SX "+ scaleX+ " bY " + backX + " M "+ marginX);
        progressRect.transform.localPosition = new Vector3((scaleX/2 - backX) + marginX*2, 0, 0);
        spriteRenderer.sortingOrder = 2;
        Debug.Log("Back sprite bounds: " + backSprite.bounds);
        Debug.Log("Progress sprite bounds: " + spriteRenderer.sprite.bounds);
    }
}
