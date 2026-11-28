using SQLite;
using PROVA2.Models;

namespace PROVA2.Data;

//Matheus Penteado de Barros Pantojo - CB3031501

public class LivroDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public LivroDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Livro>().Wait();
    }

    public Task<List<Livro>> ObterLivrosAsync() =>
        _database.Table<Livro>().OrderBy(l => l.NomeLivro).ToListAsync();

    public Task<int> GuardarLivroAsync(Livro livro) =>
        livro.Id != 0 ? _database.UpdateAsync(livro) : _database.InsertAsync(livro);

    public Task<int> ExcluirLivroAsync(Livro livro) =>
        _database.DeleteAsync(livro);
}