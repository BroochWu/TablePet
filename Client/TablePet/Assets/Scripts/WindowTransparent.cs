using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using System;
using UnityEditor.VersionControl;

public class WindowTransparent : MonoBehaviour
{
    [DllImport("user32.dll")]
    public static extern int MessageBox(IntPtr hwnd, string text, string caption, uint type);

    private void Start()
    {
        MessageBox(new IntPtr(0), "Hello!", "yeeeee", 0);
    }
}
