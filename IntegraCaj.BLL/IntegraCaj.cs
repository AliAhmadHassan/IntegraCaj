using System;
using System.Collections.Generic;

using System.Text;

namespace IntegraCaj.BLL
{
    public class IntegraCaj
    {
        public List<DTO.IntegraCaj> Select()
        {
            return new DAL.IntegraCaj().Select();
        }

        public DTO.IntegraCaj SelectById(int Id)
        {
            return new DAL.IntegraCaj().SelectById(Id);
        }

        public List<DTO.IntegraCaj> SelectByImportado(bool Importado)
        {
            return new DAL.IntegraCaj().SelectByImportado(Importado);
        }

        public List<DTO.IntegraCaj> SelectByConsultado(bool Consultado)
        {
            return new DAL.IntegraCaj().SelectByConsultado(Consultado);
        }

        public int Inserir(DTO.IntegraCaj Entidade)
        {
            return new DAL.IntegraCaj().Inserir(Entidade);
        }

        public void Alterar(DTO.IntegraCaj Entidade)
        {
            new DAL.IntegraCaj().Alterar(Entidade);
        }

        public void UltimaTela(int Id, string UltimaTela)
        {
            new DAL.IntegraCaj().UltimaTela(Id, UltimaTela);
        }
    }
}
