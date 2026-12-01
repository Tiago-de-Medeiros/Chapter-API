namespace ApiLivros.Models;

public class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public int? QuantidadePaginas { get; set; } // = pode ser nulo no banco
    public bool? Disponivel { get; set; }
}