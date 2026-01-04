using System;
using System.Configuration;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml.Serialization;
using System.Windows.Forms;
using IntegraCaj.DTO;
using Interop.ShDocVw;
using mshtml;

namespace IntegraCaj.BLL
{
    public class ConsultaCaj
    {
        static AutoResetEvent documentComplete = new AutoResetEvent(false);
        IntPtr ip = IntPtr.Zero;
        HTMLPorBrowse _html = new HTMLPorBrowse();
        ManipularForms _Form;

        private System.Timers.Timer timer = new System.Timers.Timer(10000);
        bool Falha = false;


        public void exemplo()
        {
            _Form = new ManipularForms(ip, "Sem Título - Bloco de notas");
            _Form.SetFocus();
            _Form.SendText("Teste");
            _Form.Maximiza();
            _Form.MouseMove(50, 400);
            
        }

        public void Consulta(bool VerificaRegistros)
        {

            timer.Elapsed += new System.Timers.ElapsedEventHandler(timer_Elapsed);

            List<DTO.IntegraCaj> entidades = new BLL.IntegraCaj().SelectByConsultado(false);
            if ((entidades.Count == 0) && (VerificaRegistros))
            {
                if (MessageBox.Show("Nenhum solicitação encontrada, deseja abrir o Caj mesmo assim?", "Sem Solicitações", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    AbreCajV2();
                else
                    return;
            }
            else

                AbreCajV2();



            _Form = new ManipularForms(ip, "terminalcaj - Windows Internet Explorer");
            System.Diagnostics.Stopwatch st = new Stopwatch();
            string res = string.Empty;
            _Form.SetFocus();
            int processoId = 0;
            Process[] processes = Process.GetProcessesByName("iexplore");
            if (processes != null && processes.Length > 0)
            {
                for (int i = 0; i < processes.Length; i++)
                {
                    if (processes[i].MainWindowTitle.Contains("terminalcaj - Windows Internet Explorer"))
                    {
                        processoId = (int)processes[i].MainWindowHandle;
                    }
                }
            }

            InternetExplorer ie = null;
            Interop.ShDocVw.ShellWindows allBrowsers = new Interop.ShDocVw.ShellWindows();
            for (int i = 0; i < allBrowsers.Count && ie == null; i++)
            {
                InternetExplorer ieaux = (InternetExplorer)allBrowsers.Item(i);
                if (ieaux != null)
                {
                    if (ieaux.HWND == processoId)
                        ie = ieaux;
                    string teste = ieaux.LocationURL;
                }
            }
            if (ie == null) throw new Exception("Failed to attach to IE");

            ie.DocumentComplete += new DWebBrowserEvents2_DocumentCompleteEventHandler(ie_DocumentComplete);

            System.Diagnostics.Debug.WriteLine("\nNavigating to the Web app");
            object missing = Type.Missing;

            HTMLDocument theDoc = (HTMLDocument)ie.Document;

            HTMLInputElement TextB = null;

            BLL.IntegraCaj _integraCaj = new BLL.IntegraCaj();

            while (true)
            {
                entidades.Clear();
                entidades = new BLL.IntegraCaj().SelectByConsultado(false);

                foreach (DTO.IntegraCaj entidade in entidades)
                {
                    st.Reset();
                    st.Start();

                    res = string.Empty;
                    _html.InsereValor(theDoc, TextB, "in_1090_2", "01");

                    _html.script(theDoc, TextB, "document.forms[0].submit();");
                    //PressKeyEnter();
                    AguardaCarregarPagina();
                    _html.InsereValor(theDoc, TextB, "in_1569_2", "03");

                    _html.script(theDoc, TextB, "document.forms[0].submit();");
                    AguardaCarregarPagina();

                    //in_602_5 -- Operação -- "30110"
                    //in_610_15 -- Contrato -- "1659523"
                    _html.InsereValor(theDoc, TextB, "in_602_5", entidade.Operacao);
                    _html.InsereValor(theDoc, TextB, "in_610_15", entidade.Contrato);
                    _html.script(theDoc, TextB, "document.forms[0].submit();");

                    AguardaCarregarPagina();

                    res = _html.Copiar(theDoc, res, entidade.Id);

                    if ((res.Contains("(CONSULTE MENU COBRANCA JUDICIAL)")) && (res.Contains("ORCOZOL")))
                    {
                        _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                        AguardaCarregarPagina();

                        _html.script(theDoc, TextB, "ms('[pf8]', 'HATSForm')");
                        AguardaCarregarPagina();

                        _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                        AguardaCarregarPagina();


                        res = string.Empty;
                        _html.InsereValor(theDoc, TextB, "in_1090_2", "02");

                        _html.script(theDoc, TextB, "document.forms[0].submit();");
                        //PressKeyEnter();
                        AguardaCarregarPagina();
                        _html.InsereValor(theDoc, TextB, "in_1568_2", "02");

                        _html.script(theDoc, TextB, "document.forms[0].submit();");
                        AguardaCarregarPagina();

                        //in_602_5 -- Operação -- "30110"
                        //in_610_15 -- Contrato -- "1659523"
                        _html.InsereValor(theDoc, TextB, "in_602_5", entidade.Operacao);
                        _html.InsereValor(theDoc, TextB, "in_610_15", entidade.Contrato);
                        _html.script(theDoc, TextB, "document.forms[0].submit();");

                        documentComplete.WaitOne();

                        res = _html.Copiar(theDoc, res, entidade.Id);
                    }

                    if ((res.Contains("CAJD/T"))
                        || (res == entidade.Operacao)
                        || (res.Contains("CONTRATO NAO ENCONTRADO"))
                        || (res.Contains("CONTRATO SEM COBRANCA OU EM TRANSFERENCIA "))
                        || (res.Contains("SITUACAO : LIQ. PREJUIZO    EM"))
                        || (res.Contains("CONTRATO COM COBRANCA ENCERRADA"))
                        || (res.Contains("OPER.BAIXADA     EM"))
                        )
                    {

                        entidade.Retorno = theDoc.body.innerText;//ProcessaCAJD_T(res);
                        entidade.Consultado = true;
                        entidade.DataConsulta = DateTime.Now;
                        entidade.TempoConsulta = st.ElapsedMilliseconds;
                        entidade.Erro = true;

                        new BLL.IntegraCaj().Alterar(entidade);

                        _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                        AguardaCarregarPagina();

                        _html.script(theDoc, TextB, "ms('[pf8]', 'HATSForm')");
                        AguardaCarregarPagina();

                        _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                        AguardaCarregarPagina();

                        st.Stop();

                        System.Diagnostics.Debug.WriteLine("Tempo para consulta: " + st.ElapsedMilliseconds.ToString());

                        continue;
                    }


                    #region Tela de Guerra - ProcessaCAJD_F
                    res = _html.Copiar(theDoc, res, entidade.Id);
                    while (!theDoc.body.innerText.Contains("ULT.PAG."))
                    {
                        _html.script(theDoc, TextB, "ms('[pf2]', 'HATSForm')");
                        AguardaCarregarPagina();
                        res = _html.Copiar(theDoc, res, entidade.Id);
                    }
                    Contrato contrato = ProcessaCAJD_F(res);
                    #endregion

                    #region Parcelas - ProcessaCAJD_G
                    _html.script(theDoc, TextB, "ms('[pf6]', 'HATSForm')");
                    AguardaCarregarPagina();

                    contrato.Parcelas.AddRange(ProcessaCAJD_G(_html.Copiar(theDoc, entidade.Id)));

                    while (!theDoc.body.innerText.Contains("ULT.PAG."))
                    {
                        _html.script(theDoc, TextB, "ms('[pf2]', 'HATSForm')");
                        AguardaCarregarPagina();
                        contrato.Parcelas.AddRange(ProcessaCAJD_G(_html.Copiar(theDoc, entidade.Id)));
                    }
                    #endregion


                    _html.script(theDoc, TextB, "ms('[pf7]', 'HATSForm')");
                    AguardaCarregarPagina();
                    try
                    {
                        ProcessaCAJD_V(_html.Copiar(theDoc, entidade.Id), contrato);
                    }
                    catch (Exception erro)
                    {
                        entidade.Retorno = @"------------------------ERRO------------------------
Favor Contatar seu Supervisor
Não encontrado [ENC.MORAT], [MULTA] ou [PRINCIPAL]
------------------------ERRO------------------------

Ultima tela Lida
****************************************************

" + _html.Copiar(theDoc, entidade.Id);//ProcessaCAJD_T(res);
                        entidade.Consultado = true;
                        entidade.DataConsulta = DateTime.Now;
                        entidade.TempoConsulta = st.ElapsedMilliseconds;
                        entidade.Erro = true;

                        new BLL.IntegraCaj().Alterar(entidade);

                        _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                        AguardaCarregarPagina();

                        _html.script(theDoc, TextB, "ms('[pf8]', 'HATSForm')");
                        AguardaCarregarPagina();

                        _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                        AguardaCarregarPagina();

                        st.Stop();

                        System.Diagnostics.Debug.WriteLine("Tempo para consulta: " + st.ElapsedMilliseconds.ToString());

                        continue;
                    }

                    _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                    AguardaCarregarPagina();

                    if (contrato.Produto.ToUpper().Contains("LEASING"))
                    {
                        contrato.Anotacoes = string.Format("VLR P/ QUITACAO : {0} \r\nENC.MORAT       : {1}\r\nMULTA           : {2}\r\n------------------------------------\r\nPRINCIPAL       : {3}\r\nCLASS           : {4}",
                            contrato.Quitacao.ToString("C2").PadLeft(18, ' '),
                            contrato.Mora.ToString("C2").PadLeft(18, ' '),
                            contrato.Multa.ToString("C2").PadLeft(18, ' '),
                            (contrato.Quitacao - contrato.Mora - contrato.Multa).ToString("C2").PadLeft(18, ' '),
                            contrato.Class);
                    }
                    else
                    {
                        contrato.Anotacoes = string.Format("PRINCIPAL       : {0}\r\nCLASS           : {1}",
                            contrato.TotalPrincipal.ToString("C2").PadLeft(18, ' '),
                            contrato.Class);
                    }

                    _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                    AguardaCarregarPagina();

                    _html.script(theDoc, TextB, "ms('[pf8]', 'HATSForm')");
                    AguardaCarregarPagina();

                    _html.script(theDoc, TextB, "ms('[pf5]', 'HATSForm')");
                    AguardaCarregarPagina();

                    st.Stop();

                    System.Diagnostics.Debug.WriteLine("Tempo para consulta: " + st.ElapsedMilliseconds.ToString());

                    XmlSerializer XmlCartoes = new XmlSerializer(typeof(Contrato), "Contrato");
                    StringWriter StrWriterXml = new StringWriter();
                    XmlCartoes.Serialize(StrWriterXml, contrato);

                    entidade.Retorno = StrWriterXml.ToString();
                    entidade.Consultado = true;
                    entidade.DataConsulta = DateTime.Now;
                    entidade.TempoConsulta = st.ElapsedMilliseconds;

                    new BLL.IntegraCaj().Alterar(entidade);
                }
                System.Threading.Thread.Sleep(5000);
            }

        }

        private void ProcessaCAJD_V(string p, Contrato contrato)
        {
            decimal Mora = 0, Multa = 0, Quitacao = 0;

            contrato.Mora = Convert.ToDecimal(p.Substring(p.LastIndexOf("ENC.MORAT :") + 11, 19));
            contrato.Multa = Convert.ToDecimal(p.Substring(p.LastIndexOf("MULTA     :") + 11, 19));
            contrato.TotalPrincipal = Convert.ToDecimal(p.Substring(p.LastIndexOf("PRINCIPAL :") + 11, 19));
        }

        private string ProcessaCAJD_T(string res)
        {
            string Assessoria = "Esta na assessoria: " + res.Substring(res.IndexOf("ESCRITORIO :") + 12, 37).Trim();

            return Assessoria;
        }

        #region
        private void AbreCaj()
        {
            Process[] processes = Process.GetProcessesByName("iexplore");
            if (processes != null && processes.Length > 0)
            {
                for (int i = 0; i < processes.Length; i++)
                {
                    try
                    {
                        processes[i].Kill();
                    }
                    catch
                    {
                    }
                }
            }
            System.Threading.Thread.Sleep(1000);
            Application.DoEvents();
            InternetExplorer ie = new InternetExplorer();
            ie.Visible = true;
            Application.DoEvents();
            ie.DocumentComplete += new DWebBrowserEvents2_DocumentCompleteEventHandler(ie2_DocumentComplete);
            ie.Navigate("https://ww59.itau.com.br/portalcaj/acesso.jsp");
            documentComplete.WaitOne();
            HTMLDocument theDoc = (HTMLDocument)ie.Document;
            Application.DoEvents();
            HTMLInputElement TextB = null;
            _html.InsereValor(theDoc, TextB, "eBusinessId", ConfigurationManager.AppSettings["application.Caj.Usuario"].ToString());
            _html.InsereValor(theDoc, TextB, "senha", ConfigurationManager.AppSettings["application.Caj.Senha"].ToString());
            _html.script(theDoc, TextB, "document.forms[0].submit();");
            documentComplete.WaitOne();
            Application.DoEvents();
            System.Threading.Thread.Sleep(5000);
            Application.DoEvents();

            _Form = new ManipularForms(ie.HWND, "Banco Itaú - Processos de Apoio a Cobrança");
            _Form.SetFocus();
            _Form.PressCtrlAlpha("1");

            _html.script(theDoc, TextB, "abreTerminal('caj');");

            System.Threading.Thread.Sleep(10000);
            Application.DoEvents();

            _Form.SetFocus();
            _Form.PressCtrlAlpha("t");
            _Form.SendText("https://ww59.itau.com.br/terminalcaj/entry");
            _Form.PressKeyEnter();



            //Process.Start("iexplore.exe", "https://ww59.itau.com.br/terminalcaj/entry");
            System.Threading.Thread.Sleep(10000);

        }
        private void AbreCajV2()
        {

            Process[] processes = Process.GetProcessesByName("iexplore");
            if (processes != null && processes.Length > 0)
            {
                for (int i = 0; i < processes.Length; i++)
                {
                    try
                    {
                        processes[i].Kill();
                    }
                    catch
                    {
                    }
                }
            }
            System.Threading.Thread.Sleep(1000);
            Application.DoEvents();
            InternetExplorer ie = new InternetExplorer();
            ie.Visible = true;
            Application.DoEvents();
            ie.DocumentComplete += new DWebBrowserEvents2_DocumentCompleteEventHandler(ie2_DocumentComplete);
            ie.Navigate2("https://www.itau.com.br/caj");

            AguardaCarregarPagina();


            for (int i = 0; i < 16; i++)
            {
                AguardaCarregarPagina();
                Application.DoEvents();
            }

            System.Threading.Thread.Sleep(2000);

            _Form = new ManipularForms(ie.HWND, "Banco Itaú - Processos de Apoio a Cobrança");
            _Form.SetFocus();
            _Form.Maximiza();
            _Form.PressKeyF("F5");

            for (int i = 0; i < 16; i++)
            {
                AguardaCarregarPagina();
                Application.DoEvents();
            }

            System.Threading.Thread.Sleep(2000);
            _Form.SendText(ConfigurationManager.AppSettings["application.Caj.Usuario"].ToString());
            _Form.PressKeyTab();
            System.Threading.Thread.Sleep(500);
            _Form.SendText(ConfigurationManager.AppSettings["application.Caj.Senha"].ToString());
            _Form.PressKeyEnter();

            System.Diagnostics.Debug.WriteLine("Abriu Tela");



            for (int i = 0; i < 3; i++)
            {
                AguardaCarregarPagina();
            }

            System.Threading.Thread.Sleep(500);

            _Form.MouseMove(50, 400);
            _Form.MouseClick(50, 400);
            for (int i = 0; i < 2; i++)
            {
                _Form.PressKeyTab();
                System.Threading.Thread.Sleep(50);
                Application.DoEvents();
            }
            _Form.PressKeyEnter();

            System.Threading.Thread.Sleep(15000);
            _Form.PressCtrlAlpha("n");
            System.Threading.Thread.Sleep(2000);
            _Form.PressKeyTab();
            _Form.SendText("https://ww59.itau.com.br/terminalcaj/entry");
            _Form.PressKeyEnter();
            System.Threading.Thread.Sleep(10000);

            Application.DoEvents();

        }

        private void AguardaCarregarPagina()
        {
            timer.Enabled = true;
            timer.Start();
            documentComplete.WaitOne();
            timer.Stop();
            timer.Enabled = false;
            Application.DoEvents();
            if (Falha)
                throw new Exception("Browser Abriu em Branco");
        }

        private static void ie2_DocumentComplete(object pDisp, ref object URL)
        {
            documentComplete.Set();
            System.Diagnostics.Debug.WriteLine(URL);
        }
        #endregion

        private static void ie_DocumentComplete(object pDisp, ref object URL)
        {
            documentComplete.Set();
        }

        void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            timer.Stop();
            timer.Enabled = false;
            Falha = true;
            documentComplete.Set();

        }

        private Contrato ProcessaCAJD_F(string Texto)
        {
            string strAux = Texto;

            #region Contrato
            Contrato contrato = new Contrato();
            contrato.TaxaJuros = Convert.ToDecimal(strAux.Substring(strAux.IndexOf("TAXA JUROS      :") + 17, 20).Trim());
            contrato.Plano = Convert.ToInt32(strAux.Substring(strAux.IndexOf("PLANO                      :") + 28, 15).Trim());
            contrato.Operacao = strAux.Substring(strAux.IndexOf("OPERACAO/CONTRATO :") + 19, 6).Trim();
            contrato.NumContrato = strAux.Substring(strAux.IndexOf("OPERACAO/CONTRATO :") + 19 + 9, 20).Trim();
            contrato.Situacao = strAux.Substring(strAux.IndexOf("SITUACAO :") + 10, 17).Trim();
            contrato.Quitacao = Convert.ToDecimal(strAux.Substring(strAux.IndexOf("VLR P/ QUITACAO :") + 17, 17).Trim());
            contrato.Produto = strAux.Substring(strAux.IndexOf("OPERACAO/CONTRATO :") + 43, 37).Trim();
            contrato.Class = strAux.Substring(strAux.IndexOf("CLASS:") + 6, 14).Trim();


            contrato.Parcelas = new List<Parcela>();
            #endregion Contrato

            #region Garantia
            int pontoGarantia = Texto.IndexOf("GARANTIA/BENS CADASTRADOS");
            contrato.Garantias = new List<Garantia>();
            contrato.Garantias.Add(new Garantia()
            {
                Marca = strAux.Substring(strAux.IndexOf("MARCA:", pontoGarantia) + 6, 14).Trim(),
                Modelo = strAux.Substring(strAux.IndexOf("MODELO:", pontoGarantia) + 7, 23).Trim(),
                Ano = strAux.Substring(strAux.IndexOf("ANO:", pontoGarantia) + 4, 14).Trim(),
                Placa = strAux.Substring(strAux.IndexOf("PLACA:", pontoGarantia) + 6, 14).Trim(),
                Chassis = strAux.Substring(strAux.IndexOf("CHASSIS:", pontoGarantia) + 8, 40).Trim()
            });
            #endregion Garantia

            #region Residencial
            int pontoResidencial = Texto.IndexOf("ENDERECO RESIDENCIAL DO CLIENTE");
            contrato.Residenciais = new List<Residencial>();
            contrato.Residenciais.Add(new Residencial()
            {
                ENDERECO = strAux.Substring(strAux.IndexOf("ENDERECO :", pontoResidencial) + 10, 54).Trim(),
                CEP = strAux.Substring(strAux.IndexOf("CEP:", pontoResidencial) + 4, 12).Trim(),
                BAIRRO = strAux.Substring(strAux.IndexOf("BAIRRO   :", pontoResidencial) + 10, 18).Trim(),
                CIDADE = strAux.Substring(strAux.IndexOf("CIDADE :", pontoResidencial) + 8, 28).Trim(),
                ESTADO = strAux.Substring(strAux.IndexOf("ESTADO :", pontoResidencial) + 8, 8).Trim(),
                TELEFONE = strAux.Substring(strAux.IndexOf("TELEFONE :", pontoResidencial) + 10, 21).Trim(),
                RAMAL = strAux.Substring(strAux.IndexOf("RAMAL :", pontoResidencial) + 7, 42).Trim(),
                CELULAR = strAux.Substring(strAux.IndexOf("CELULAR  :", pontoResidencial) + 10, 70).Trim()
            });
            #endregion Residencial

            #region Comercial
            int pontoComercial = Texto.IndexOf("ENDERECO COMERCIAL DO CLIENTE");
            contrato.Comerciais = new List<Comercial>();
            contrato.Comerciais.Add(new Comercial()
            {
                ENDERECO = strAux.Substring(strAux.IndexOf("ENDERECO :", pontoComercial) + 10, 54).Trim(),
                CEP = strAux.Substring(strAux.IndexOf("CEP:", pontoComercial) + 4, 12).Trim(),
                BAIRRO = strAux.Substring(strAux.IndexOf("BAIRRO   :", pontoComercial) + 10, 18).Trim(),
                CIDADE = strAux.Substring(strAux.IndexOf("CIDADE :", pontoComercial) + 8, 28).Trim(),
                ESTADO = strAux.Substring(strAux.IndexOf("ESTADO :", pontoComercial) + 8, 8).Trim(),
                TELEFONE = strAux.Substring(strAux.IndexOf("TELEFONE :", pontoComercial) + 10, 21).Trim(),
                RAMAL = strAux.Substring(strAux.IndexOf("RAMAL :", pontoComercial) + 7, 42).Trim()
            });
            #endregion Comercial



            return contrato;
        }

        private List<Parcela> ProcessaCAJD_G(string Texto)
        {
            Texto = Texto.Replace("\r\n", "\r");
            string[] linhas = Texto.Split('\r');

            List<Parcela> parcelas = new List<Parcela>();

            foreach (string linha in linhas)
            {
                if (linha.Contains("PRINCIPAL :"))
                {
                    Parcela parcela = new Parcela();
                    parcela.NumParcela = Convert.ToInt32(linha.Substring(0, 7).Trim());
                    parcela.Vencimento = Convert.ToDateTime(linha.Substring(7, 10).Trim());
                    parcela.Principal = Convert.ToDecimal(linha.Substring(63, 17).Trim());
                    parcelas.Add(parcela);
                }
            }

            return parcelas;
        }

        //        private void btnProcessa_Click(object sender, EventArgs e)
        //        {
        //            Contrato contrato = ProcessaCAJD_F(@"                                                                                                                                                                         
        //  BANCO ITAU               CONTROLE DE ATRASOS       CAJD/F 
        //  19/08/13         FICHA DE COBRANCA          14:15:42 
        //  ------------------------------------------------------------------------------- 
        //  DEVEDOR : HELIO ANTONIO RIBEIRO                        CPF : 047.471.736-41     
        //  OPERACAO/CONTRATO : 30110 - 000000001659523     AUTOBANK MOTO PRE PF            
        //  DADOS DA OPERACAO                                              DADOS DO ATRASO  
        //  ESCRI67800 : 38919 - ORCOZOL ASS CONS COB S/C LTDA   FONE:(0011)3243-8900       
        //  AGENCIA  : 7805 PLAT ITCRED MOTOS BH    DT.AT: 16/08/2013  CLASS:CORRENTISTAS   
        //  SITUACAO : VENCIDA         DESDE 11/12/2012   TIPO: COBRANCA EM ANALISE         
        //  SCORE DE CREDITO: BAIXO RISCO                 EMPRESA : BANCO ITAUCARD          
        //  CLASSIF REVENDA : B                  PLANO                      : 048           
        //  CONTA CORRENTE  : 0000  00000-0      PARCELAS PAGAS             : 011           
        //  DATA OPERACAO   : 11/01/2012         PARCELAS PAGAS COM ATRASO  : 001           
        //  VLR CONTRATADO  :         7.500,00   PARCELAS EM ATRASO         : 009           
        //  DATA VENCIMENTO : 11/01/2016         MAIOR ATRASO               : 011/0248 DIAS 
        //  TAXA JUROS      :   2,500000         MEDIA DE ATRASO            :        1 DIAS 
        //  INDEXADOR       : PRE-FIXADA         PRIMEIRA PARCELA EM ATRASO : 011/0248 DIAS 
        //  NR.RECEBER (CL) : 00000165952-3      DATA PRIM. PARC. EM ATRASO : 11/12/2012    
        //  VLR P/ QUITACAO :         9.059,18   VLR PRIM PARC EM ATRASO :           389,31 
        //  VLR P/ RENEGOCIA:         8.933,22   VALOR EM ATRASO         :         3.124,96 
        //    
        //  PAG.   001               CONTINUA 
        // -AVANCA 
        //  -RETROC. 
        //  -CET 
        //  -RETORNA 
        //  -PARC. 
        //  -CADASTRO 
        //  -MENU 
        //  -COBRANCA ");

        //            contrato.Parcelas.AddRange(ProcessaCAJD_G(@"  BANCO ITAU               CONTROLE DE ATRASOS       CAJD/G 
        //  19/08/13         FICHA DE COBRANCA          14:15:44 
        //  ------------------------------------------------------------------------------- 
        //  DEVEDOR : HELIO ANTONIO RIBEIRO                        CPF : 047.471.736-41     
        //  OPERACAO/CONTRATO : 30110 - 000000001659523     AUTOBANK MOTO PRE PF            
        //    
        //  PARCELAS EM ABERTO - VALORES ATUALIZADOS ATE O DIA DE HOJE                      
        //  PARC  DTA.VENCTO  ATRASO     NR. RECEBIMENTO      VALORES A RECEBER             
        //  011   11/12/2012  0248 DIAS    011001659520       PRINCIPAL :            297,33 
        //                                                    ENC.MORAT :             87,08 
        //                                                    MULTA     :              5,95 
        //                                                    DESCONTO  :              0,00 
        //                                                    TOTAL     :            390,36 
        //    
        //  012   11/01/2013  0217 DIAS    012001659528       PRINCIPAL :            297,33 
        //                                                    ENC.MORAT :             76,32 
        //                                                    MULTA     :              5,95 
        //                                                    DESCONTO  :              0,00 
        //                                                    TOTAL     :            379,60 
        //    
        //    
        //  PAG.   001               CONTINUA 
        //  ----  -AVANCA 
        //  -RETROCEDE 
        //  -RETORNA 
        //  -PARCELAS PAGAS 
        //  -TOTAIS 
        //  -TERMINA "));

        //            contrato.Parcelas.AddRange(ProcessaCAJD_G(@"  BANCO ITAU               CONTROLE DE ATRASOS       CAJD/G 
        //  19/08/13         FICHA DE COBRANCA          14:15:45 
        //  ------------------------------------------------------------------------------- 
        //  DEVEDOR : HELIO ANTONIO RIBEIRO                        CPF : 047.471.736-41     
        //  OPERACAO/CONTRATO : 30110 - 000000001659523     AUTOBANK MOTO PRE PF            
        //    
        //  PARCELAS EM ABERTO - VALORES ATUALIZADOS ATE O DIA DE HOJE                      
        //  PARC  DTA.VENCTO  ATRASO     NR. RECEBIMENTO      VALORES A RECEBER             
        //  013   11/02/2013  0186 DIAS    013001659526       PRINCIPAL :            297,33 
        //                                                    ENC.MORAT :             65,57 
        //                                                    MULTA     :              5,95 
        //                                                    DESCONTO  :              0,00 
        //                                                    TOTAL     :            368,85 
        //    
        //  014   11/03/2013  0158 DIAS    014001659524       PRINCIPAL :            297,33 
        //                                                    ENC.MORAT :             55,86 
        //                                                    MULTA     :              5,95 
        //                                                    DESCONTO  :              0,00 
        //                                                    TOTAL     :            359,14 
        //    
        //    
        //  PAG.   002               CONTINUA 
        //  ----  -AVANCA 
        //  -RETROCEDE 
        //  -RETORNA 
        //  -PARCELAS PAGAS 
        //  -TOTAIS 
        //  -TERMINA "));

        //            XmlSerializer XmlCartoes = new XmlSerializer(typeof(Contrato), "Contrato");
        //            StringWriter StrWriterXml = new StringWriter();
        //            XmlCartoes.Serialize(StrWriterXml, contrato);
        //        }
    }
}
