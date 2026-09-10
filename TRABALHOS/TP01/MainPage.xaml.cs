namespace TP01;
//Matheus Penteado de Barros Pantojo - 3031501

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Validação do botão OK
    private async void OnOkClicked(object sender, EventArgs e)
    {
        string id = TxtId.Text ?? "";
        string senha = TxtPass.Text ?? "";

        // Validação solicitada no enunciado: admin e senha@dmin
        if (id == "admin" && senha == "1234")
        {
            await DisplayAlert("Sucesso", "Logou com sucesso", "OK");
        }
        else
        {
            await DisplayAlert("Erro", "Login não autorizado", "OK");
        }
    }

    // Botão Limpar e reposicionamento do cursor
    private void OnLimparClicked(object sender, EventArgs e)
    {
        TxtId.Text = string.Empty;
        TxtPass.Text = string.Empty;

        // Reposiciona o cursor no campo ID
        TxtId.Focus();
    }

    // Botão Créditos
    private async void OnCreditosClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Créditos", "Autores do APP:\nMatheus Penteado de Barros Pantojo", "OK");
    }
}