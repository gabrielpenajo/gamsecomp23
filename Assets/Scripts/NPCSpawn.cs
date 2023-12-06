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

    [SerializeField] float potion2Timer = 35;
    [SerializeField] float mushroomCruTimer = 10;
    [SerializeField] float potion1Timer = 28;
    [SerializeField] float mushroomCozidoTimer = 17.5f;
    [SerializeField] float mushroomAzulTimer = 19;
    [SerializeField] float mushroomNaoAzulTimer = 11;

    [SerializeField] float fase1Mod = 2;
    [SerializeField] float fase2Mod = 1.75f;
    [SerializeField] float fase3Mod = 1.25f;
    [SerializeField] float fase4Mod = 1f;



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
                Debug.Log(0);
                pedidos = new List<SpawnPedido>
                {
                    new SpawnPedido(0, Items.Mushroom, mushroomCruTimer * fase1Mod),
                    new SpawnPedido(2, Items.MushroomNaoAzul, mushroomNaoAzulTimer * fase1Mod),
                    new SpawnPedido(4, Items.MushroomAzul, mushroomAzulTimer * fase1Mod)
                };
                break;
            case 1:
                Debug.Log(1);
                pedidos = new List<SpawnPedido>
                    {
                        new SpawnPedido(0, Items.Mushroom, mushroomCruTimer * fase2Mod),
                        new SpawnPedido(4, Items.MushroomAzul, mushroomAzulTimer * fase2Mod),
                        new SpawnPedido(15, Items.Potion1, potion1Timer * fase2Mod),
                        new SpawnPedido(15, Items.Potion2, potion2Timer * fase2Mod),
                    };
                break;
            case 2:
                Debug.Log(2);
                pedidos = new List<SpawnPedido>
                    {
                        new SpawnPedido(0, Items.MushroomAzul, mushroomAzulTimer * fase3Mod),
                        new SpawnPedido(2.5f, Items.Potion1, potion1Timer * fase3Mod),
                        new SpawnPedido(12, Items.Potion1, potion1Timer * fase3Mod),
                        new SpawnPedido(21, Items.Potion2, potion2Timer * fase3Mod),
                        new SpawnPedido(32, Items.Potion2, potion2Timer * fase3Mod),
                        new SpawnPedido(37.5f, Items.Potion1, potion1Timer * fase3Mod),
                        new SpawnPedido(39, Items.MushroomAzul, mushroomAzulTimer * fase3Mod)
                    };
                break;

            default:
                Debug.Log(3);
                pedidos = new List<SpawnPedido>
                    {
                        new SpawnPedido(0, Items.MushroomAzul, mushroomAzulTimer * fase4Mod),
                        new SpawnPedido(3, Items.Potion1, potion1Timer * fase4Mod),
                        new SpawnPedido(11, Items.MushroomAzul, mushroomAzulTimer * fase4Mod),
                        new SpawnPedido(22, Items.Potion1, potion1Timer * fase4Mod),
                        new SpawnPedido(27, Items.Potion2, potion2Timer * fase4Mod),
                        new SpawnPedido(33, Items.Potion1, potion1Timer * fase4Mod),
                        new SpawnPedido(43.5f, Items.MushroomAzul, mushroomAzulTimer * fase4Mod),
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
            NPC.transform.position = new Vector3(transform.position.x, transform.position.y, 0);
            pedidos.RemoveAt(0);
        }
        if (pedidos.Count == 0)
        {
            pc.finished = true;
        }
    }
}
