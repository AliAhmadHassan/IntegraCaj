using System;
using System.Collections.Generic;
using System.Text;

namespace IntegraCaj.DTO
{
    public class Contrato
    {
        public string Operacao { get; set; }
        public string NumContrato { get; set; }
        public decimal TaxaJuros { get; set; }
        public int Plano { get; set; }
        public string Situacao { get; set; }

        public string Anotacoes { get; set; }
        public string Produto { get; set; }
        public decimal TotalPrincipal { get; set; }
        public decimal Quitacao { get; set; }
        public decimal Mora { get; set; }
        public decimal Multa { get; set; }
        public string Class { get; set; }

        public List<Garantia> Garantias { get; set; }

        public List<Residencial> Residenciais { get; set; }
        public List<Comercial> Comerciais { get; set; }

        public List<Parcela> Parcelas { get; set; }
    }
}
