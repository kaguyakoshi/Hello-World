using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace HelloGravity
{
    internal static class Program
    {
        private const uint SHCNE_CREATE = 0x00000002;
        private const uint SHCNF_PATHW = 0x0005;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern void SHChangeNotify(uint wEventId, uint uFlags, string dwItem1, string dwItem2);

        [STAThread]
        private static void Main()
        {
            try
            {
                // 1. デスクトップに HelloWorld.txt を作成
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string txtPath = Path.Combine(desktopPath, "HelloWorld.txt");
                string txtContent = "Hello World！！";

                File.WriteAllText(txtPath, txtContent, new UTF8Encoding(false));
                SHChangeNotify(SHCNE_CREATE, SHCNF_PATHW, txtPath, null);

                // 2. 「こんにちは 重力」を表示する HTML を生成
                string appDataDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "HelloGravity"
                );
                Directory.CreateDirectory(appDataDir);

                string htmlPath = Path.Combine(appDataDir, "hello_gravity.html");
                string htmlContent = BuildHtml();
                File.WriteAllText(htmlPath, htmlContent, new UTF8Encoding(false));

                // 3. 標準ブラウザで開く
                Process.Start(new ProcessStartInfo
                {
                    FileName = htmlPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "実行中にエラーが発生しました:\n" + ex.Message,
                    "HelloGravity",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private static string BuildHtml()
        {
            return @"<!DOCTYPE html>
<html lang=""ja"">
<head>
  <meta charset=""UTF-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <title>こんにちは 重力</title>
  <style>
    * {
      box-sizing: border-box;
      margin: 0;
      padding: 0;
    }

    body {
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      font-family: ""Yu Gothic UI"", ""Meiryo"", ""Hiragino Kaku Gothic ProN"", sans-serif;
      background: radial-gradient(circle at 20% 20%, #1d2b64, #0f172a 60%, #020617);
      color: #f8fafc;
      overflow: hidden;
    }

    .card {
      text-align: center;
      padding: 3.5rem 4.5rem;
      border-radius: 24px;
      background: rgba(255, 255, 255, 0.08);
      border: 1px solid rgba(255, 255, 255, 0.16);
      backdrop-filter: blur(12px);
      box-shadow: 0 24px 60px rgba(0, 0, 0, 0.45);
      animation: float 4s ease-in-out infinite;
    }

    h1 {
      font-size: clamp(2.5rem, 6vw, 4.5rem);
      font-weight: 700;
      letter-spacing: 0.08em;
      background: linear-gradient(120deg, #93c5fd, #c4b5fd, #f9a8d4);
      -webkit-background-clip: text;
      background-clip: text;
      color: transparent;
    }

    p {
      margin-top: 1.25rem;
      font-size: 1rem;
      color: #cbd5e1;
      letter-spacing: 0.04em;
    }

    @keyframes float {
      0%, 100% {
        transform: translateY(0px);
      }
      50% {
        transform: translateY(-12px);
      }
    }
  </style>
</head>
<body>
  <main class=""card"">
    <h1>こんにちは 重力</h1>
    <p>デスクトップに HelloWorld.txt を作成しました。</p>
  </main>
</body>
</html>";
        }
    }
}
