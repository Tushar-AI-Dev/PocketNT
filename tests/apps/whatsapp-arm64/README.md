# WhatsApp ARM64 launch probe

PocketNT v0.5.5, Windows 10.0.26300.10251, WhatsApp Desktop 2.2649.103.0 ARM64, .NET 8.0.15.

This reproduces a startup failure. It does not install WhatsApp or provide a package identity. No APK change is needed. No app or runtime binaries are included.

## Results

1. Launching WhatsApp.Root.exe with the runtime directories on PATH exits with 0xE0434352. First-chance logging identifies REGDB_E_CLASSNOTREG (0x80040154) for DeploymentInitializeOptions.
2. Activating a side-by-side manifest in the startup thread succeeds but leaves that error unchanged.
3. The included .NET startup hook resolves the two deployment factories through the official Windows App Runtime DLL using CsWinRT's ActivationHandler. Both return S_OK. DeploymentManager.Initialize now throws “The process has no package identity.” The process exits with 0xE0434352 before displaying a window. See result.txt.

The next useful test requires a process launched with a registered package identity and its dependency graph. Loading the runtime DLLs alone is insufficient. Later startup stages remain untested.

## Reproduction

Use an isolated, trusted test folder in PocketNT. Put check.cmd and Hook.cs beside the following directories containing the extracted, verified ARM64 packages from Microsoft. Use the architecture-specific package inside the WhatsApp bundle.

| Directory | Package | Version |
| --- | --- | --- |
| app | 5319275A.WhatsAppDesktop | 2.2649.103.0 |
| runtime | Microsoft.WindowsAppRuntime.2 | 2.7.2.0 |
| desktop | Microsoft.VCLibs.140.00.UWPDesktop | 14.0.33728.0 |
| vc | Microsoft.VCLibs.140.00 | 14.0.33519.0 |

Double-click check.cmd in Explorer. It compiles Hook.cs with the Windows ARM64 .NET Framework compiler and starts WhatsApp with a process-local startup hook. Inspect build.txt, failure.txt and status.txt. The hook logs first-chance exceptions, which may include handled errors. Use only for startup diagnostics and do not sign in. Delete the test folder after use.
