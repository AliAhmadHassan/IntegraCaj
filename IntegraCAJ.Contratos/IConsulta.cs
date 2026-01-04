using System;
using System.Collections.Generic;

using System.Text;
using System.ServiceModel;

namespace IntegraCAJ.Contratos
{
    [ServiceContract]
    public interface IConsulta
    {
        [OperationContract]
        IntegraCaj.DTO.Contrato ConsultaCaj(string Operacao, string Contrato);
    }
}