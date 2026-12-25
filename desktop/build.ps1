$ErrorActionPreference='Stop'
Push-Location -LiteralPath (Split-Path $PSScriptRoot -Parent)
try {
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /win32manifest:desktop\app.manifest /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:Microsoft.Web.WebView2.Core.dll /reference:Microsoft.Web.WebView2.WinForms.dll /reference:Accessibility.dll /resource:docs\Pond.html,pond.html /out:MurkDesktop.exe desktop\Desktop.cs
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

} finally {
    Pop-Location
}
