
using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModCate;
using ListaDeCompras.ConsoleApp.ModProducto;

namespace ListaDeCompras.ConsoleApp;

public class TelaPrincipal 
{   
    private readonly RepositorioCategoria repositorioCategoria = new RepositorioCategoria();
    private readonly RepositorioProducto repositorioProducto = new RepositorioProducto();

    public TelaPrincipal()
    {
        Categoria categoria = new Categoria("Café", CorCategoria.Vermelha);
        repositorioCategoria.Cadastrar(categoria);

        Producto producto = new Producto("Nescafé Tradicional", "140 g", 24.00m, categoria);
        repositorioProducto.Cadastrar(producto);
    }
    public ITelaOpcoes? ApresentarMenuOpcoesPrincipal()
    {
        Console.Clear();
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Lista de Compras");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("1 - Gerenciar categorias");
        Console.WriteLine("2 - Gerenciar produtos");
        Console.WriteLine("3 - Gerenciar listas de compras");
        Console.WriteLine("4 - Gerenciar itens de listas de compras");
        Console.WriteLine("S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");
        string? opcaoMenuPrincipal = Console.ReadLine()?.ToUpper();

        if(opcaoMenuPrincipal == "1")
            return new TelaCategoria(repositorioCategoria);
        
        if(opcaoMenuPrincipal == "2")
            return new TelaProducto(repositorioProducto, repositorioCategoria);
        return null;
    }

}
