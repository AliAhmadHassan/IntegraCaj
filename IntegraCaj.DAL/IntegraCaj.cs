using System;
using System.Collections.Generic;

using System.Text;
using IntegraCaj.DTO;
using System.Data.SqlClient;
using System.Configuration;

namespace IntegraCaj.DAL
{
    public class IntegraCaj
    {
        public List<DTO.IntegraCaj> Select()
        {
            List<DTO.IntegraCaj> LRetorno = new List<DTO.IntegraCaj>();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SPSIntegraCaj", conn))
                {
                    try
                    {
                        conn.Open();

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        using (SqlDataReader Dr = cmd.ExecuteReader())
                        {
                            while (Dr.Read())
                            {
                                LRetorno.Add(Auxiliar.RetornaDadosEntidade<DTO.IntegraCaj>(Dr));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally { }
                }
            }
            return LRetorno;
        }

        public DTO.IntegraCaj SelectById(int Id)
        {
            DTO.IntegraCaj Retorno = new DTO.IntegraCaj();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SPSIntegraCajById", conn))
                {
                    try
                    {
                        conn.Open();

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Id);
                        using (SqlDataReader Dr = cmd.ExecuteReader())
                        {
                            while (Dr.Read())
                            {
                                Retorno = Auxiliar.RetornaDadosEntidade<DTO.IntegraCaj>(Dr);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally { }
                }
            }
            return Retorno;
        }

        public List<DTO.IntegraCaj> SelectByImportado(bool Importado)
        {
            List<DTO.IntegraCaj> LRetorno = new List<DTO.IntegraCaj>();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SPSIntegraCajByImportado", conn))
                {
                    try
                    {
                        conn.Open();

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Importado", Importado);
                        using (SqlDataReader Dr = cmd.ExecuteReader())
                        {
                            while (Dr.Read())
                            {
                                LRetorno.Add(Auxiliar.RetornaDadosEntidade<DTO.IntegraCaj>(Dr));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally { }
                }
            }
            return LRetorno;
        }

        public List<DTO.IntegraCaj> SelectByConsultado(bool Consultado)
        {
            List<DTO.IntegraCaj> LRetorno = new List<DTO.IntegraCaj>();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SPSIntegraCajByConsultadoPeloRobo", conn))
                {
                    try
                    {
                        conn.Open();

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Consultado", Consultado);
                        cmd.Parameters.AddWithValue("@Robo", int.Parse(ConfigurationManager.AppSettings["application.Robo"].ToString()));
                        using (SqlDataReader Dr = cmd.ExecuteReader())
                        {
                            while (Dr.Read())
                            {
                                LRetorno.Add(Auxiliar.RetornaDadosEntidade<DTO.IntegraCaj>(Dr));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally { }
                }
            }
            return LRetorno;
        }

        public int Inserir(DTO.IntegraCaj Entidade)
        {
            object result = 0;
            using (var Conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (var cmd = new SqlCommand("SPIIntegraCaj", Conn))
                {
                    try
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        var parametros = Auxiliar.GeraParametros<DTO.IntegraCaj>(Entidade);

                        foreach (SqlParameter Param in parametros)
                            cmd.Parameters.Add(Param);

                        Conn.Open();
                        result = cmd.ExecuteScalar();
                        Entidade.GetType().GetProperty("Id").SetValue(Entidade, Convert.ToInt32(result), null);
                    }
                    catch
                    {
                        throw new Exception("Erro ao inserir registro.");
                    }
                    finally
                    {
                    }
                }
            }
            return Convert.ToInt32(result);
        }

        public void Alterar(DTO.IntegraCaj Entidade)
        {
            using (var Conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (var cmd = new SqlCommand("SPUIntegraCaj", Conn))
                {
                    try
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        foreach (SqlParameter Param in Auxiliar.GeraParametros<DTO.IntegraCaj>(Entidade))
                        {
                            cmd.Parameters.Add(Param);
                        }
                        Conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch
                    {
                        throw new Exception("Erro ao Alterar registro");
                    }
                    finally
                    {
                    }
                }
            }
        }

        public void UltimaTela(int Id, string UltimaTela)
        {
            using (var Conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IntegraCajConnectionString"].ConnectionString))
            {
                using (var cmd = new SqlCommand("SPUIntegraCajUltimaTela", Conn))
                {
                    try
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Id);
                        cmd.Parameters.AddWithValue("@UltimaTela", UltimaTela);

                        Conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch
                    {
                        throw new Exception("Erro ao Alterar registro");
                    }
                    finally
                    {
                    }
                }
            }
        }
    }
}
