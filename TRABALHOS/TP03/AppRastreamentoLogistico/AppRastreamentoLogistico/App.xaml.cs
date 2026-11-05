using Microsoft.Extensions.DependencyInjection;

// Trabalho Prático 03 - Rastreamento Logístico
// Dupla: Matheus Penteado de Barros Pantojo CB3031501 e João Victor Gomes sinopoli Cb3032094

namespace AppRastreamentoLogistico
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}