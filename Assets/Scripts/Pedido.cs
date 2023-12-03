
using static RecipeController;

public class Pedido
{
    public Items pedido;
    public Cliente cliente;
    public double tempoEsperando;
    public Pedido(Items pedido, Cliente cliente, double tempoEsperando)
    {
        this.pedido = pedido;
        this.cliente = cliente;
        this.tempoEsperando = tempoEsperando;
    }
}