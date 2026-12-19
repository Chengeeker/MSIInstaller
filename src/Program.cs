// Copyright (c) 2026 Chengeeker. SPDX-License-Identifier: MIT
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Windows.Forms;
using Chengeeker.AppInfo;

[assembly: System.Reflection.AssemblyTitle("MSIInstaller")]
[assembly: System.Reflection.AssemblyVersion("1.0.2.0")]

internal static class Program
{
    internal static readonly Product Current = new Product("MSIInstaller", "1.0.2", "MSIInstaller", "", "MSIInstaller", "MIT");

    internal static bool IsPackage(string path)
    {
        return !String.IsNullOrWhiteSpace(path) && path.IndexOf('"') < 0 &&
            String.Equals(Path.GetExtension(path), ".msi", StringComparison.OrdinalIgnoreCase) && File.Exists(path);
    }

    private static int Install(string path)
    {
        try
        {
            if (!IsPackage(path))
            {
                MessageBox.Show("请选择可用的 MSI 安装包。", Current.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 2;
            }
            using (Process.Start(new ProcessStartInfo {
                FileName = Path.Combine(Environment.SystemDirectory, "msiexec.exe"),
                Arguments = "/i \"" + Path.GetFullPath(path) + "\"",
                UseShellExecute = true,
                Verb = "runas"
            })) { }
            return 0;
        }
        catch (Win32Exception error)
        {
            if (error.NativeErrorCode == 1223) return 1;
        }
        catch (ArgumentException) { }
        catch (IOException) { }
        catch (NotSupportedException) { }
        catch (UnauthorizedAccessException) { }
        MessageBox.Show("无法启动 Windows Installer。", Current.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return 1;
    }

    private static void Pick()
    {
        using (var picker = new OpenFileDialog { Title = "选择 MSI 文件", Filter = "Windows Installer (*.msi)|*.msi", CheckFileExists = true, RestoreDirectory = true })
        {
            if (picker.ShowDialog() == DialogResult.OK) Install(picker.FileName);
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if (args.Length != 0) return Install(args[0]);
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        using (var form = new InfoWindow(Current, Pick)) Application.Run(form);
        return 0;
    }
}
