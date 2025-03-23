using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Vortice.Win32;

namespace Rift.Backend;


/// <summary>
/// This class will be important to get user input for ImGui
/// </summary>
public class WindowMessageInterceptor
{

    [DllImport("user32.dll", SetLastError = true, EntryPoint = "SetWindowLong")]
    private static extern IntPtr SetWindowLong32b(IntPtr hWnd, int nIndex, IntPtr value);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr value);

    public static IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr value)
    {
        if (IntPtr.Size == 4)
        {
            return SetWindowLong32b(hWnd, nIndex, value);
        }

        return SetWindowLongPtr(hWnd, nIndex, value);
    }
    
    // [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    // public static extern IntPtr CallWindowProc(WndProcDelegate lpPrevWndFunc, IntPtr hWnd, uint uMsg, UIntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint uMsg, UIntPtr wParam, IntPtr lParam);

    private IntPtr _windowHandle;
    private delegate IntPtr WndProcDelegate(IntPtr hwnd, uint Message, UIntPtr wParam, IntPtr lParam);
    private WndProcDelegate _wndProcDelegate;
    private IntPtr _originalWndProc;



    public WindowMessageInterceptor(IntPtr hWnd){
        _windowHandle = hWnd;
        _wndProcDelegate = CustomWndProc;
        // _wndProcDelegate = new WndProcDelegate(CustomWndProc);
        IntPtr functionPtr =   Marshal.GetFunctionPointerForDelegate(_wndProcDelegate);
        _originalWndProc = SetWindowLong(_windowHandle, -4, functionPtr);
    }

    private IntPtr CustomWndProc(IntPtr hwnd, uint Message, UIntPtr wParam, IntPtr lParam){
        Logger.Bruce("Win32").Information($"Window message {Message}");
        return CallWindowProc(_originalWndProc, hwnd, Message, wParam, lParam);
    }

    public void Restore(){

    }
}