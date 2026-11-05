using AppRastreamentoLogistico.ViewModels;

namespace AppRastreamentoLogistico;

// Trabalho Prático 03 - Rastreamento Logístico
// Dupla: Matheus Penteado de Barros Pantojo CB3031501 e João Victor Gomes sinopoli Cb3032094

public partial class ResultadoPage : ContentPage
{
    // Construtor que recebe a ViewModel com os dados já carregados
    public ResultadoPage(RastreamentoViewModel viewModel)
    {
        InitializeComponent();

        // Define a ViewModel recebida como o contexto de dados desta página
        BindingContext = viewModel;
    }
}