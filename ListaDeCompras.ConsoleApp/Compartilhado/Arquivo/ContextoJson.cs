
using ListaDeCompras.ConsoleApp.ModCate;
using ListaDeCompras.ConsoleApp.ModProducto;
using ListaDeCompras.ConsoleApp.ModListaCompras;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ListaDeCompras.ConsoleApp.Compartilhado.Arquivo;

public class ContextoJson
{
    public List<Categoria> Categoria { get; set; } = new List<Categoria>();
    public List<Producto> Productos { get; set; } = new List<Producto>();
    public List<ListaCompras> ListaCompras { get; set; } = new List<ListaCompras>();

    public void Salvar()
    {
        string caminhoDiretorio = "C:\\Users\\Paty\\Downloads";

        string caminhoArquivo = caminhoDiretorio + "\\dados.json";

        JsonSerializerOptions opcoesJson = new JsonSerializerOptions();
        opcoesJson.WriteIndented = true;
        opcoesJson.ReferenceHandler = ReferenceHandler.Preserve;

        string jsonString = JsonSerializer.Serialize(this, opcoesJson);

        File.WriteAllText(caminhoArquivo, jsonString);
    }

    public void Carregar()
    {
        string caminhoDiretorio = "C:\\Users\\Paty\\Downloads";

        string caminhoArquivo = caminhoDiretorio + "\\dados.json";

        string jsonString = File.ReadAllText(caminhoArquivo);

        JsonSerializerOptions opcoesJson = new JsonSerializerOptions();
        opcoesJson.ReferenceHandler = ReferenceHandler.Preserve;

        ContextoJson? contextoSalvo = JsonSerializer.Deserialize<ContextoJson>(jsonString, opcoesJson);

        if (contextoSalvo == null)
            return;

        this.Categoria = contextoSalvo.Categoria;
        this.Productos = contextoSalvo.Productos;
        this.ListaCompras = contextoSalvo.ListaCompras;
    }
}
