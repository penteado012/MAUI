using System;
using System.Collections.Generic;
using System.Text;

namespace AppRastreamentoLogistico.Models
{
    public class EventoRastreamento
    {
        public DateTime DataHora { get; set; }
        public string Localizacao { get; set; }
        public string Descricao { get; set; }
    }
}
