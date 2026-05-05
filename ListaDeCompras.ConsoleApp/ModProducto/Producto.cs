using System;
using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModCate;

namespace ListaDeCompras.ConsoleApp.ModProducto;

public class Producto : EntidadeBase
{


    public string Nome { get; private set; }
    public string UnidadeMedida { get; private set; }
    public decimal PrecoAprox { get; private set; }
    public Categoria Categoria { get; private set; }

    public Producto(string nome, string unidadeMedida, p)
    {
    }
    public override void AtualizarDados(EntidadeBase entidadeAtualizada)
    {
        throw new NotImplementedException();
    }

    public override string[] Validar()
    {
        throw new NotImplementedException();
    }
}
