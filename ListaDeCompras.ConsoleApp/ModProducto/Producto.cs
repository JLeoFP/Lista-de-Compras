
using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModCate;

namespace ListaDeCompras.ConsoleApp.ModProducto;

public class Producto : EntidadeBase
{
    public string Nome { get;  set; }
    public string UnidadeMedida { get;  set; }
    public decimal PrecoAprox { get;  set; }
    public Categoria Categoria { get;  set; }

    public Producto()
    {
        
    }

    public Producto(string nome, string unidadeMedida, decimal precoAprox,Categoria categoria)
    {
        Nome =nome;
        UnidadeMedida = unidadeMedida;
        PrecoAprox = precoAprox;
        Categoria = categoria;
    }
    
    public override List<string> Validar()
    {
        List<string> erros = new List<string>();

        if (Nome.Length < 2 || Nome.Length > 100)
            erros.Add("O campo \"Nome\" deve conter entre 2 e 100 caracteres.");

        if (string.IsNullOrWhiteSpace(UnidadeMedida))
            erros.Add("O campo \"Unidade de Medida\" deve ser preenchido.");

        if (PrecoAprox == 0)
            erros.Add("O campo \"Preço Aproximado\" deve ser preenchido.");

        return erros;
    }
    public override void AtualizarDados(EntidadeBase entidadeAtualizada)
    {
        Producto produtoAtualizado = (Producto)entidadeAtualizada;

        Nome = produtoAtualizado.Nome;
        UnidadeMedida = produtoAtualizado.UnidadeMedida;
        PrecoAprox = produtoAtualizado.PrecoAprox;
        Categoria = produtoAtualizado.Categoria;
    }
}
