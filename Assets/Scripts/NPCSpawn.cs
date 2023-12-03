using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static RecipeController;

public class NPCSpawn : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject NPCPrefab;
    [SerializeField] GameObject center;
    [SerializeField] int Case;

    private List<Sprite> sprites; 

    float time = 0;

    private List<SpawnPedido> pedidos;

    public class SpawnPedido
    {
        public float spawnTime;
        public Items pedido;
        public float timeToWait;

        public SpawnPedido(float spawnTime, Items pedido, float timeToWait)
        {
            this.spawnTime = spawnTime;
            this.pedido = pedido;
            this.timeToWait = timeToWait;
        }
    }

    void Start()
    {
        sprites = Resources.LoadAll<Sprite>("Sprites/Characters/NPC/NPC").ToList<Sprite>();
        if (Case == 0)
        {
            pedidos = new List<SpawnPedido>
            {
                new SpawnPedido(0, Items.Mushroom, 30),
            };
        }else
        {
            pedidos = new List<SpawnPedido>
                {
                    new SpawnPedido(0, Items.Mushroom, 30),
                    new SpawnPedido(10, Items.Mushroom, 30),
                    new SpawnPedido(30, Items.Mushroom, 30),
                };
        }
       

        pedidos.Sort((a, b) => a.spawnTime.CompareTo(b.spawnTime));
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if (pedidos.Count > 0 && time >= pedidos[0].spawnTime)
        {
            GameObject NPC = Instantiate(NPCPrefab, transform.position, Quaternion.identity);
            SpriteRenderer spriteRenderer = NPC.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprites[Random.Range(0, sprites.Count)];
            Cliente cliente = NPC.GetComponent<Cliente>();
            cliente.pedido = pedidos[0].pedido;
            cliente.center = center;
            cliente.spawn = gameObject;
            cliente.timeToWait = pedidos[0].timeToWait;
            NPC.transform.position = transform.position;
            pedidos.RemoveAt(0);
        }
        if (pedidos.Count == 0)
        {
            PedidosController.finished = true;
        }
    }
}
