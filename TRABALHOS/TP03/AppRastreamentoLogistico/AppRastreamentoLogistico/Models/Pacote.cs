using System;
using System.Collections.Generic;
using System.Text;

namespace AppRastreamentoLogistico.Models
{
    public class Pacote
    {
        public string IdRastreamento { get; set; }
        public string Status { get; set; }
        public DateTime DataEnvio { get; set; }
        public DateTime DataPrevistaEntrega { get; set; }
        public string LocalizacaoAtual { get; set; }
        public List<EventoRastreamento> HistoricoEventos { get; set; }
    }
}
