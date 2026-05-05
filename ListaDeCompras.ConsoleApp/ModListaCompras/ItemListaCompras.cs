using System.Security.Cryptography;
using ListaDeCompras.ConsoleApp.ModProducto;

namespace ListaDeCompras.ConsoleApp.ModListaCompras;

public class ItemListaCompras
{
    public string Id { get; private set; }
    public Producto Producto { get; private set; }
    public int Quantidade { get; private set; }
    public decimal Preco
    {
        get
        {
            return Producto.PrecoAprox * Quantidade;
        }
    }

    public ItemListaCompras(Producto producto, int quantidade)
    {
        Id = Convert
                .ToHexString(RandomNumberGenerator.GetBytes(4))
                .ToLower()
                .Substring(0, 7);

        Producto = producto;
        Quantidade = quantidade;
    }
}
