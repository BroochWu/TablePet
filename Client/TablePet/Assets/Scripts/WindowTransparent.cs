using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using System;

public class WindowTransparent : MonoBehaviour
{
    [DllImport("user32.dll")]
    public static extern int MessageBox(IntPtr hwnd, string text, string caption, uint type);

    struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;

    }
    [DllImport("user32.dll")]
    static extern IntPtr GetActiveWindow();
    //获取活动窗口句柄

    [DllImport("Dwmapi.dll")]
    static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);


    extern int SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);
    const int GWL_EXSTYLE = -20;
    const uint WS_EX_LAYERED = 0x00080000;
    //修改窗口属性
    const uint WS_EX_TRANSPARENT = 0x00000020;

    //窗口始终置顶
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    //设置颜色键的标志
    const uint LWA_COLORKEY = 0x00000001;
    IntPtr hWnd;

    private void Start()
    {
        // MessageBox(new IntPtr(0), "Hello!", "yeeeee", 0);

#if !UNITY_EDITOR
        hWnd = GetActiveWindow();
        MARGINS margins = new MARGINS { cxLeftWidth = -1 };
        DwmExtendFrameIntoClientArea(hWnd, ref margins);
        SetWindowLong(hWnd, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT);
        //窗体中所有颜色=0的地方变为透明
        SetLayeredWindowAttributes(hWnd,0,0,LWA_COLORKEY);

        SetWindowPos(hWnd,HWND_TOPMOST,0,0,0,0,0);
#endif

        //让程序能在后台运行
        Application.runInBackground = true;
    }
}
