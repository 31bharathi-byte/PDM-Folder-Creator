\
using System;
using System.Windows.Forms;

namespace PdmFolderCreator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
