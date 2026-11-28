using SQLite;

namespace PROVA2.Models;

//Matheus Penteado de Barros Pantojo - CB3031501

public class Livro
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string NomeLivro { get; set; } = string.Empty;
    public string NomeAutor { get; set; } = string.Empty;
    public string EmailAutor { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
}