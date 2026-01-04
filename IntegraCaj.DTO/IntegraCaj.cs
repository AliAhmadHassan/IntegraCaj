using System;
using System.Collections.Generic;

using System.Text;

namespace IntegraCaj.DTO
{
    public class IntegraCaj
    {
        public int Id { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Operacao { get; set; }
        public string Contrato { get; set; }
        public string Retorno { get; set; }
        public DateTime DataConsulta { get; set; }
        public long TempoConsulta { get; set; }
        public bool Consultado { get; set; }
        public bool Importado { get; set; }
        public bool Erro { get; set; }
    }
}
