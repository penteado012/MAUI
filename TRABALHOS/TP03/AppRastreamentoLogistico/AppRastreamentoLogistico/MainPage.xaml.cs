using AppRastreamentoLogistico.ViewModels;

// Trabalho Prático 03 - Rastreamento Logístico
// Dupla: Matheus Penteado de Barros Pantojo CB3031501 e João Victor Gomes sinopoli Cb3032094

namespace AppRastreamentoLogistico
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnBuscarPacoteClicked(object sender, EventArgs e)
        {
            // Pegamos a ViewModel atual da página
            var viewModel = (RastreamentoViewModel)BindingContext;

            // Verificamos se o usuário digitou algo antes de navegar
            if (!string.IsNullOrWhiteSpace(viewModel.CodigoBusca))
            {
                // Navega para a página de resultados passando a ViewModel como contexto
                // (O erro vermelho no ResultadoPage vai sumir no próximo passo quando criarmos a página)
                await Navigation.PushAsync(new ResultadoPage(viewModel));
            }
            else
            {
                await DisplayAlert("Atenção", "Por favor, insira um código de rastreamento.", "OK");
            }
        }
    }
}