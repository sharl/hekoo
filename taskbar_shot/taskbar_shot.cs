using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

internal class taskbar_shot
{
    // FOLDERID_Pictures
    private static readonly Guid FolderIdPictures =
        new("33E28130-4E1E-4676-835A-98395C3BC3BB");

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(
        string? lpClassName,
        string? lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetWindowRect(
        IntPtr hWnd,
        out RECT lpRect);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHGetKnownFolderPath(
        [MarshalAs(UnmanagedType.LPStruct)] Guid rfid,
        uint dwFlags,
        IntPtr hToken,
        out IntPtr ppszPath);

    [DllImport("ole32.dll")]
    private static extern void CoTaskMemFree(IntPtr pv);

    private static string PicturesDir()
    {
        IntPtr path = IntPtr.Zero;

        try
        {
            int result = SHGetKnownFolderPath(
                FolderIdPictures, 0, IntPtr.Zero, out path);

            if (result == 0)
                return Marshal.PtrToStringUni(path)!;
        }
        finally
        {
            if (path != IntPtr.Zero)
                CoTaskMemFree(path);
        }

        return Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.UserProfile),
            "Pictures");
    }

    private static void Main()
    {
        // タスクバーのウィンドウハンドルを取得
        IntPtr hwnd = FindWindow("Shell_TrayWnd", null);

        if (hwnd == IntPtr.Zero)
            throw new Exception("Shell_TrayWnd not found");

        // タスクバーの矩形を取得
        if (!GetWindowRect(hwnd, out RECT rect))
            throw new System.ComponentModel.Win32Exception(
                Marshal.GetLastWin32Error());

        int width = rect.Right - rect.Left;
        int height = rect.Bottom - rect.Top;

        // スクリーンショット
        using var bitmap = new Bitmap(width, height);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.CopyFromScreen(
                rect.Left,
                rect.Top,
                0,
                0,
                new Size(width, height),
                CopyPixelOperation.SourceCopy);
        }

        // 保存先とファイル名
        string pictures = PicturesDir();
        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

        string output = Path.Combine(
            pictures, $"taskbar_{stamp}.png");

        Directory.CreateDirectory(pictures);

        // PNG 保存
        bitmap.Save(output, ImageFormat.Png);

        Console.WriteLine(output);
    }
}
