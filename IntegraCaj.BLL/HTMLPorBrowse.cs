using System;
using System.Collections.Generic;

using System.Text;
using Interop.ShDocVw;
using mshtml;

namespace IntegraCaj.BLL
{
    public class HTMLPorBrowse
    {
        public string Copiar(InternetExplorer ie)
        {
            return Copiar(ie, "");
        }

        public string Copiar(InternetExplorer ie, string res)
        {
            ie.ExecWB(OLECMDID.OLECMDID_SELECTALL, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);
            ie.ExecWB(OLECMDID.OLECMDID_COPY, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);
            ie.ExecWB(OLECMDID.OLECMDID_CLEARSELECTION, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);

            System.Windows.Forms.Application.DoEvents();

            System.Windows.Forms.IDataObject data = System.Windows.Forms.Clipboard.GetDataObject();
            if (data.GetDataPresent(System.Windows.Forms.DataFormats.Text))
            {
                res += data.GetData(System.Windows.Forms.DataFormats.Text).ToString();
            }
            return res;
        }

        public string Copiar(HTMLDocument theDoc, int IdEntidade)
        {
            return Copiar(theDoc, "", IdEntidade);
        }
        public string Copiar(HTMLDocument theDoc, string res, int IdEntidade)
        {

            res += theDoc.body.innerText;

            new BLL.IntegraCaj().UltimaTela(IdEntidade, theDoc.body.innerText);

            return res;
        }

        public string CopiarCampo(InternetExplorer ie)
        {
            string res = string.Empty;
            try
            {
                ie.ExecWB(OLECMDID.OLECMDID_COPY, OLECMDEXECOPT.OLECMDEXECOPT_DONTPROMPTUSER);

                System.Windows.Forms.Application.DoEvents();

                System.Windows.Forms.IDataObject data = System.Windows.Forms.Clipboard.GetDataObject();
                if (data.GetDataPresent(System.Windows.Forms.DataFormats.Text))
                {
                    res += data.GetData(System.Windows.Forms.DataFormats.Text).ToString();
                }
            }
            catch
            {
            }
            return res;
        }

        public void InsereValor(HTMLDocument theDoc, HTMLInputElement TextB, string Campo, string Valor)
        {
            TextB = (HTMLInputElement)theDoc.getElementById(Campo);
            TextB.value = Valor;
        }

        public void clicar(HTMLDocument theDoc, HTMLInputElement TextB, string Campo)
        {
            TextB = (HTMLInputElement)theDoc.getElementById(Campo);
            TextB.click();
        }

        public void script(HTMLDocument theDoc, HTMLInputElement TextB, string Command)
        {
            IHTMLWindow2 parentWindow = theDoc.parentWindow;
            if (parentWindow != null)
                parentWindow.execScript(Command, "javascript");

        }

        public void Submit(HTMLDocument theDoc, HTMLInputElement TextB, string Command)
        {


        }
    }
}
