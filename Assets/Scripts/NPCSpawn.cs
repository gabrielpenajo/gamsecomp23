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

    PedidosController pc;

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
        Case = PlayerPrefs.GetInt("Level", 0);
        pc = GameObject.FindWithTag("pedidoController").GetComponent<PedidosController>();
        switch (Case) { 
            case 0:
                pedidos = new List<SpawnPedido>
                {
                    new SpawnPedido(0, Items.Mushroom, 30),
                    new SpawnPedido(2, Items.MushroomNaoAzul, 30),
                    new SpawnPedido(4, Items.MushroomAzul, 50)
                };
                break;
            case 1:
        
                pedidos = new List<SpawnPedido>
                    {
                        new SpawnPedido(0, Items.Mushroom, 30),
                        new SpawnPedido(4, Items.MushroomAzul, 50),
                        new SpawnPedido(15, Items.Potion1, 50),
                        new SpawnPedido(15, Items.Potion2, 60),
                    };
                break;
            case 2:

                pedidos = new List<SpawnPedido>
                    {
                        new SpawnPedido(0, Items.Potion1, 20),
                        new SpawnPedido(0, Items.MushroomAzul, 15),
                        new SpawnPedido(10, Items.Potion1, 20),
                        new SpawnPedido(20, Items.Potion2, 30),
                        new SpawnPedido(30, Items.Potion2, 30),
                        new SpawnPedido(35, Items.Potion1, 20),
                        new SpawnPedido(35, Items.MushroomAzul, 15)
                    };
                break;

            default:

                pedidos = new List<SpawnPedido>
                    {
                        new SpawnPedido(0, Items.MushroomAzul, 15),
                        new SpawnPedido(0, Items.Potion1, 20),
                        new SpawnPedido(10, Items.MushroomAzul, 15),
                        new SpawnPedido(20, Items.Potion1, 20),
                        new SpawnPedido(20, Items.Potion2, 30),
                        new SpawnPedido(30, Items.Potion1, 20),
                        new SpawnPedido(40, Items.MushroomAzul, 15),
                    };
                break;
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
            NPC.transform.position = 1 * transform.position;
            pedidos.RemoveAt(0);
        }
        if (pedidos.Count == 0)
        {
            pc.finished = true;
        }
    }
}
