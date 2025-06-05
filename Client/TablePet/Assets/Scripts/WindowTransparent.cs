using UnityEngine;
using System.Runtime.InteropServices;
using System;

public class WindowTransparent : MonoBehaviour
{
    [StructLayout(LayoutKind.Sequential)]
    struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    // 声明 Windows API 函数
    [DllImport("user32.dll")]
    static extern IntPtr GetActiveWindow();

    [DllImport("Dwmapi.dll")]
    static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    [DllImport("user32.dll")]
    static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

    // 添加 SetWindowPos 的声明
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int X,
        int Y,
        int cx,
        int cy,
        uint uFlags
    );

    // 窗口置顶标志
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    const uint SWP_NOSIZE = 0x0001;
    const uint SWP_NOMOVE = 0x0002;

    const int GWL_EXSTYLE = -20;
    const uint WS_EX_LAYERED = 0x00080000;
    const uint LWA_COLORKEY = 0x00000001;
    const uint LWA_ALPHA = 0x00000002;

    private IntPtr hWnd;

    private void Start()
    {
#if !UNITY_EDITOR
        hWnd = GetActiveWindow();

        // 设置窗口扩展样式为分层窗口
        SetWindowLong(hWnd, GWL_EXSTYLE, WS_EX_LAYERED);

        // Camera.main.backgroundColor = new Color(0,1,32/255f);
        Camera.main.backgroundColor = new Color(0,0,0);
        // 定义颜色键（绿色 RGB: #00FF20(BGR:20FF00为透明区域）
        SetLayeredWindowAttributes(hWnd, 0x000000, 0, LWA_COLORKEY);

        // 设置窗口置顶
        SetWindowPos(
            hWnd, 
            HWND_TOPMOST, 
            0, 0, 0, 0, 
            SWP_NOSIZE | SWP_NOMOVE
        );

        // 允许程序在后台运行
        Application.runInBackground = true;
#endif
    }
}