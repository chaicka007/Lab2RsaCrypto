using System;
using System.Windows.Forms;
using RsaCrypto.UI;

namespace RsaCrypto;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
