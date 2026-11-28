using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using PROVA2.Data;
using PROVA2.Models;

namespace PROVA2;

//Matheus Penteado de Barros Pantojo - CB3031501

public partial class MainPage : ContentPage
{
    private readonly LivroDatabase _database;
    private int _livroEmEdicaoId = 0;

    public MainPage()
    {
        InitializeComponent();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "livros.db3");
        _database = new LivroDatabase(dbPath);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarLivrosAsync();
    }

    private async Task CarregarLivrosAsync()
    {
        var livros = await _database.ObterLivrosAsync();
        LivrosCollectionView.ItemsSource = livros;
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NomeLivroEntry.Text) ||
            string.IsNullOrWhiteSpace(NomeAutorEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailAutorEntry.Text) ||
            string.IsNullOrWhiteSpace(IsbnEntry.Text))
        {
            await DisplayAlertAsync("Atenção", "Preencha todos os campos do livro.", "OK");
            return;
        }

        var livro = new Livro
        {
            Id = _livroEmEdicaoId,
            NomeLivro = NomeLivroEntry.Text.Trim(),
            NomeAutor = NomeAutorEntry.Text.Trim(),
            EmailAutor = EmailAutorEntry.Text.Trim(),
            Isbn = IsbnEntry.Text.Trim()
        };

        await _database.GuardarLivroAsync(livro);
        LimparFormulario();
        await CarregarLivrosAsync();
    }

    private void OnEditarClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Livro livro })
        {
            _livroEmEdicaoId = livro.Id;
            NomeLivroEntry.Text = livro.NomeLivro;
            NomeAutorEntry.Text = livro.NomeAutor;
            EmailAutorEntry.Text = livro.EmailAutor;
            IsbnEntry.Text = livro.Isbn;
            SalvarBtn.Text = "Atualizar Livro";
        }
    }

    private async void OnExcluirClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Livro livro })
        {
            bool confirmar = await DisplayAlertAsync("Confirmar", $"Excluir \"{livro.NomeLivro}\"?", "Sim", "Não");
            if (confirmar)
            {
                await _database.ExcluirLivroAsync(livro);
                await CarregarLivrosAsync();
            }
        }
    }

    private void OnLimparClicked(object sender, EventArgs e) => LimparFormulario();

    private void LimparFormulario()
    {
        _livroEmEdicaoId = 0;
        NomeLivroEntry.Text = string.Empty;
        NomeAutorEntry.Text = string.Empty;
        EmailAutorEntry.Text = string.Empty;
        IsbnEntry.Text = string.Empty;
        SalvarBtn.Text = "Guardar Livro";
    }

    private async void OnLocalizacaoClicked(object sender, EventArgs e)
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                await DisplayAlertAsync("Permissão negada", "É necessário autorizar o acesso à localização.", "OK");
                return;
            }

            LocalizacaoLabel.Text = "A obter localização...";

            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            Location? local = await Geolocation.Default.GetLocationAsync(request)
                              ?? await Geolocation.Default.GetLastKnownLocationAsync();

            if (local != null)
            {
                LocalizacaoLabel.Text =
                    $"Latitude: {local.Latitude:F7}\n" +
                    $"Longitude: {local.Longitude:F7}\n" +
                    $"Precisão: {local.Accuracy:F1} m";
            }
            else
            {
                LocalizacaoLabel.Text = "Não foi possível obter a localização atual.";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro de localização", ex.Message, "OK");
        }
    }
}