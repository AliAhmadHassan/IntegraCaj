using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Configuration;
using System.Windows.Forms;
using Interop.ShDocVw;
using System.Diagnostics;
using System.Threading;
using mshtml;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using IntegraCaj.DTO;
using IntegraCaj.BLL;

namespace IntegraCaj.UI
{
    public partial class Form1 : Form
    {
        static AutoResetEvent documentComplete = new AutoResetEvent(false);
        IntPtr ip = IntPtr.Zero;
        ManipularForms _Form;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string x = Colar();

            //_Form = new ManipularForms(0, "Banco Itaú - Processos de Apoio a Cobrança");
            //_Form.MouseMove(700, 500);
            //_Form.MouseClick(50, 400);
            //for (int i = 0; i < 2; i++)
            //{
            //    _Form.PressKeyTab();
            //    System.Threading.Thread.Sleep(50);
            //    Application.DoEvents();
            //}
        }

        private static void ie2_DocumentComplete(object pDisp, ref object URL)
        {
            documentComplete.Set();
            System.Diagnostics.Debug.WriteLine(URL);
        }

        private string Copiar(InternetExplorer ie, string res)
        {
            ie.ExecWB(OLECMDID.OLECMDID_SELECTALL, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);
            ie.ExecWB(OLECMDID.OLECMDID_COPY, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);
            ie.ExecWB(OLECMDID.OLECMDID_CLEARSELECTION, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);

            System.Windows.Forms.Application.DoEvents();

            System.Windows.Forms.IDataObject data =
            System.Windows.Forms.Clipboard.GetDataObject();
            if (data.GetDataPresent(System.Windows.Forms.DataFormats.Text))
            {
                res = data.GetData(System.Windows.Forms.DataFormats.Text).ToString();
            }
            return res;
        }

        private string Colar()
        {
            string res = string.Empty;

            System.Windows.Forms.Application.DoEvents();

            System.Windows.Forms.IDataObject data =
            System.Windows.Forms.Clipboard.GetDataObject();
            if (data.GetDataPresent(System.Windows.Forms.DataFormats.Text))
            {
                res = data.GetData(System.Windows.Forms.DataFormats.Text).ToString();
            }
            return res;
        }

        private static void InsereValor(HTMLDocument theDoc, HTMLInputElement TextB, string Campo, string Valor)
        {
            TextB = (HTMLInputElement)theDoc.getElementById(Campo);
            TextB.value = Valor;
        }

        private static void clicar(HTMLDocument theDoc, HTMLInputElement TextB, string Campo)
        {
            TextB = (HTMLInputElement)theDoc.getElementById(Campo);
            TextB.click();
        }

        private static void script(HTMLDocument theDoc, HTMLInputElement TextB, string Command)
        {
            IHTMLWindow2 parentWindow = theDoc.parentWindow;
            if (parentWindow != null)
                parentWindow.execScript(Command, "javascript");
            
        }

        private static void Submit(HTMLDocument theDoc, HTMLInputElement TextB, string Command)
        {
            

        }

        [DllImport("user32.dll", EntryPoint = "FindWindow")]
        static extern IntPtr FindWindowByCaption(int ZeroOnly, string lpWindowName);

        [DllImport("User32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, int wParam, IntPtr lParam);

        [DllImport("User32.dll")]
        static extern int SetForegroundWindow(IntPtr point);

        private static void ie_DocumentComplete(object pDisp, ref object URL)
        {
            documentComplete.Set();
        }

        private void btnProcessa_Click(object sender, EventArgs e)
        {
            //new BLL.ConsultaCaj().exemplo();

            //return;
            bool VerificaRegistros = true;

            TudoDenovo:            

            try
            {
                using (StreamWriter writer = new StreamWriter("Erro.txt", true))
                    writer.WriteLine("Processo Iniciado");
                List<DTO.IntegraCaj> entity = new BLL.IntegraCaj().SelectByImportado(false);
                new BLL.ConsultaCaj().Consulta(VerificaRegistros);
            }
            catch (Exception erro)
            {
                using (StreamWriter writer = new StreamWriter("Erro.txt", true))
                    writer.WriteLine(erro.Message);

                VerificaRegistros = false;
                goto TudoDenovo;

            }
        }

        private void SetFocus()
        {
            if ((int)ip == 0)
                ip = FindWindowByCaption(0, "Google - Windows Internet Explorer");
            SetForegroundWindow(ip); 
        }

        private void PressKeyEnter()
        {
            SetFocus();
            SendKeys.SendWait(Convert.ToChar(13).ToString());
        }

        private void PressKeyF(string F)
        {
            SetFocus();
            SendKeys.SendWait("{" + F + "}");
        }

        private void PressCtrlAlpha(string Alpha)
        {
            SetFocus();
            SendKeys.Send(string.Format("^{0}", Alpha));
        }

        private void SendText(string Texto)
        {
            SetFocus();
            SendKeys.Send(string.Format("{0}", Texto));
        }

        private Contrato ProcessaCAJD_F(string Texto)
        {
            string strAux = Texto;

            Contrato contrato = new Contrato();

            contrato.TaxaJuros = Convert.ToDecimal(strAux.Substring(strAux.IndexOf("TAXA JUROS      :") + 17, 20).Trim());
            contrato.Plano = Convert.ToInt32(strAux.Substring(strAux.IndexOf("PLANO                      :") + 28, 15).Trim());
            contrato.Operacao = strAux.Substring(strAux.IndexOf("OPERACAO/CONTRATO :") + 19, 6).Trim();
            contrato.NumContrato = strAux.Substring(strAux.IndexOf("OPERACAO/CONTRATO :") + 19 + 9, 20).Trim();
            contrato.Situacao = strAux.Substring(strAux.IndexOf("SITUACAO :") + 10, 17).Trim();
            contrato.Parcelas = new List<Parcela>();
            return contrato;
        }

        private List<Parcela> ProcessaCAJD_G(string Texto)
        {
            string[] linhas = Texto.Split('\r');

            List<Parcela> parcelas = new List<Parcela>();

            foreach (string linha in linhas)
            {
                if (linha.Contains("PRINCIPAL :"))
                {
                    Parcela parcela = new Parcela();
                    parcela.NumParcela = Convert.ToInt32(linha.Substring(0, 8).Trim());
                    parcela.Vencimento = Convert.ToDateTime(linha.Substring(9, 10).Trim());
                    parcela.Principal = Convert.ToDecimal(linha.Substring(64, 19).Trim());
                    parcelas.Add(parcela);
                }
            }

            return parcelas;
        }

        private static void ie2_DocumentComplete(object pDisp, ref object URL)
        {
            documentComplete.Set();
            System.Diagnostics.Debug.WriteLine(URL);
        }
    }
}
