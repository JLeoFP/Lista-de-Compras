
using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModCate;
using ListaDeCompras.ConsoleApp.ModListaCompras;
using ListaDeCompras.ConsoleApp.ModProducto;

namespace ListaDeCompras.ConsoleApp.Utilidade;

public class TelaPrincipal 
{   
    private readonly RepositorioCategoriaEmMemoria repositorioCategoria = new RepositorioCategoriaEmMemoria();
    private readonly RepositorioProductoEmMemoria repositorioProducto = new RepositorioProductoEmMemoria();
    private readonly RepositorioListaComprasEmMemoria repositorioListaCompras = new RepositorioListaComprasEmMemoria();
    public TelaPrincipal()
    {
        Categoria categoria = new Categoria("Café", CorCategoria.Vermelha);
        repositorioCategoria.Cadastrar(categoria);

        Producto producto = new Producto("Nescafé Tradicional", "140 g", 24.00m, categoria);
        repositorioProducto.Cadastrar(producto);

        ListaCompras listaCompras = new ListaCompras("Compra do mes");
        repositorioListaCompras.Cadastrar(listaCompras);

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
        Console.WriteLine("S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");
        string? opcaoMenuPrincipal = Console.ReadLine()?.ToUpper();

        if(opcaoMenuPrincipal == "1")
            return new TelaCategoria(repositorioCategoria);
        
        if(opcaoMenuPrincipal == "2")
            return new TelaProducto(repositorioProducto, repositorioCategoria);
        if(opcaoMenuPrincipal == "3")
            return new TelaListaCompras(repositorioListaCompras, repositorioProducto);
        
        return null;
    }

}
