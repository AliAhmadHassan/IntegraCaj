using System;
using System.Collections.Generic;

using System.Text;

namespace IntegraCaj.DTO
{
    public class Parcela
    {
        public int NumParcela { get; set; }
        public DateTime Vencimento { get; set; }
        public decimal Principal { get; set; }
    }
}
