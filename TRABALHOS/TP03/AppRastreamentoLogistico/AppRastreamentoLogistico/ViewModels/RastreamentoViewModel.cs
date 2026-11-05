using System;
using System.Collections.Generic;
using System.Text;
using AppRastreamentoLogistico.Models;
using System.ComponentModel;
using System.Windows.Input;

// Trabalho Prático 03 - Rastreamento Logístico
// Dupla: Matheus Penteado de Barros Pantojo CB3031501 e João Victor Gomes sinopoli Cb3032094

namespace AppRastreamentoLogistico.ViewModels
{
    public class RastreamentoViewModel : INotifyPropertyChanged
    {
        private string _codigoBusca;
        public string CodigoBusca
        {
            get => _codigoBusca;
            set
            {
                _codigoBusca = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CodigoBusca)));
            }
        }

        private Pacote _pacoteEncontrado;
        public Pacote PacoteEncontrado
        {
            get => _pacoteEncontrado;
            set
            {
                _pacoteEncontrado = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PacoteEncontrado)));
            }
        }

        public ICommand BuscarPacoteCommand { get; }

        public RastreamentoViewModel()
        {
            BuscarPacoteCommand = new Command(BuscarPacoteSimulado);
        }

        private void BuscarPacoteSimulado()
        {
            // Simulação de dados fictícios exigida no TP
            if (!string.IsNullOrWhiteSpace(CodigoBusca))
            {
                PacoteEncontrado = new Pacote
                {
                    IdRastreamento = CodigoBusca,
                    Status = "Em Trânsito",
                    DataEnvio = DateTime.Now.AddDays(-2),
                    DataPrevistaEntrega = DateTime.Now.AddDays(3),
                    LocalizacaoAtual = "Centro de Distribuição - São Paulo/SP",
                    HistoricoEventos = new List<EventoRastreamento>
                    {
                        new EventoRastreamento { DataHora = DateTime.Now.AddDays(-2), Localizacao = "Cubatão/SP", Descricao = "Objeto postado" },
                        new EventoRastreamento { DataHora = DateTime.Now.AddDays(-1), Localizacao = "Cubatão/SP", Descricao = "Encaminhado para São Paulo/SP" },
                        new EventoRastreamento { DataHora = DateTime.Now, Localizacao = "São Paulo/SP", Descricao = "Chegou ao centro de distribuição" }
                    }
                };
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
