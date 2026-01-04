using System;
using System.Collections.Generic;

using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace IntegraCaj.BLL
{
    public class ManipularForms
    {
        IntPtr ip = IntPtr.Zero;
        string Titulo = string.Empty;

        public ManipularForms(IntPtr ip, string Titulo)
        {
            this.ip = ip;
            this.Titulo = Titulo;
        }
        public ManipularForms(int ip, string Titulo)
        {
            this.ip = (IntPtr)ip;
            this.Titulo = Titulo;
        }
        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern void mouse_event(int dwFlags, int dx, int dy, int cButtons, int dwExtraInfo);

        [DllImport("user32.dll", EntryPoint = "FindWindow")]
        static extern IntPtr FindWindowByCaption(int ZeroOnly, string lpWindowName);

        [DllImport("User32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, int wParam, IntPtr lParam);

        [DllImport("user32")]
        public static extern int SetCursorPos(int x, int y);

        [DllImport("User32.dll")]
        static extern int SetForegroundWindow(IntPtr point);
        public IntPtr SetFocus()
        {
            if ((int)ip == 0)
                ip = FindWindowByCaption(0, Titulo);
            SetForegroundWindow(ip);

            return ip;
        }

        public void PressKeyEnter()
        {
            SendKeys.SendWait(Convert.ToChar(13).ToString());
        }

        public void PressKeyTab()
        {
            SendKeys.SendWait("{TAB}");
        }

        public void PressKeyF(string F)
        {
            SendKeys.SendWait("{" + F + "}");
        }

        public void PressCtrlAlpha(string Alpha)
        {
            SendKeys.Send(string.Format("^{0}", Alpha));
        }

        public void SendText(string Texto)
        {
            SendKeys.Send(string.Format("{0}", Texto));
        }

        public void Maximiza()
        {
            ShowWindow(ip, 3);
        }

        public const int MOUSEEVENTF_LEFTDOWN = 0x02;
        public const int MOUSEEVENTF_LEFTUP = 0x04;
        public const int MOUSEEVENTF_RIGHTDOWN = 0x08;
        public const int MOUSEEVENTF_RIGHTUP = 0x10;

        public void MouseClick(int x, int y)
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, x, y, 0, 0);
            //mouse_event(MOUSEEVENTF_LEFTDOWN, x, y, 0, 0);
            //mouse_event(MOUSEEVENTF_LEFTUP, x, y, 0, 0);
        }

        public void MouseMove(int x, int y)
        {
            SetCursorPos(x, y);
        }

    }
}
