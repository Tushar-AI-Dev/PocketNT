using System;
using System.IO;
using System.Runtime.InteropServices;

public class StartupHook {
    static readonly string Root = Path.GetDirectoryName(typeof(StartupHook).Assembly.Location);
    static readonly string Log = Path.Combine(Root, "failure.txt");
    [DllImport("combase.dll", CharSet=CharSet.Unicode, ExactSpelling=true)]
    static extern int WindowsCreateString(string name, int length, out IntPtr handle);
    [DllImport("combase.dll")]
    static extern int WindowsDeleteString(IntPtr handle);
    [DllImport("Microsoft.WindowsAppRuntime.dll")]
    static extern int DllGetActivationFactory(IntPtr name, out IntPtr factory);

    static IntPtr Resolve(string name, Guid iid) {
        if (!name.StartsWith("Microsoft.Windows.ApplicationModel.WindowsAppRuntime.", StringComparison.Ordinal))
            return IntPtr.Zero;
        IntPtr h, factory, result;
        Marshal.ThrowExceptionForHR(WindowsCreateString(name, name.Length, out h));
        try {
            int hr = DllGetActivationFactory(h, out factory);
            File.AppendAllText(Log, name+" factory "+hr.ToString("X8")+"\r\n");
            if (hr < 0) return IntPtr.Zero;
            try {
                if (Marshal.QueryInterface(factory, ref iid, out result) < 0) return IntPtr.Zero;
                return result;
            } finally { Marshal.Release(factory); }
        } finally { WindowsDeleteString(h); }
    }
    static int count;
    public static void Initialize() {
        File.WriteAllText(Log, "Ready\r\n");
        AppDomain.CurrentDomain.FirstChanceException += (sender, e) => {
            if (count++ < 12)
                File.AppendAllText(Log, e.Exception.GetType().FullName+" "+e.Exception.Message+"\r\n"+Environment.StackTrace+"\r\n");
        };
        Type t = Type.GetType("WinRT.ActivationFactory, WinRT.Runtime", true);
        t.GetProperty("ActivationHandler").SetValue(null, new Func<string, Guid, IntPtr>(Resolve));
    }
}
