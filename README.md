# EnhancedDialog

A resizable, multi-monitor aware WinForms replacement for `System.Windows.Forms.MessageBox`, paired with an interactive demo playground.

## Features

- **Drop-in `MessageDialog.Show(...)` API** mirroring the standard `MessageBox.Show` overloads (with optional `owner`, `caption`, `MessageBoxButtons`, `MessageBoxIcon`, and `MessageBoxDefaultButton`).
- **Auto-sizing & resizable:** Initial dimensions fit the message and button bar within `MaxWidthFraction` / `MaxHeightFraction` of the active monitor's working area. Users can resize the dialog freely above those initial bounds.
- **Plain text & RTF support:** Strings starting with `{\rtf` are rendered as Rich Text (falling back to plain text if invalid RTF is passed).
- **Clickable links:** `http://`, `https://`, `mailto:`, and `www.` links open with the system default handler.
- **Clipboard copy:** Press `Ctrl+C` or `Ctrl+Insert` to copy the formatted dialog text (or only your selection when text is highlighted inside the message box).
- **Built-in localization:** Button labels for English (`en`), German (`de`), Spanish (`es`), and Italian (`it`) based on `CultureInfo.CurrentUICulture`.

## Usage

Copy [`EnhancedDialog/MessageDialog.cs`](EnhancedDialog/MessageDialog.cs) into any .NET Framework WinForms project and call it directly:

```csharp
using EnhancedDialog;

MessageDialog.Show(this, "Changes have been saved.", "All Set");

DialogResult result = MessageDialog.Show(
    this,
    "More info: https://example.com/docs",
    "Sync Conflict",
    MessageBoxButtons.AbortRetryIgnore,
    MessageBoxIcon.Information,
    MessageBoxDefaultButton.Button2);
```

### Configuration

| Property | Default | Description |
| --- | --- | --- |
| `MessageDialog.MaxWidthFraction` | `0.7` | Max initial width as a fraction of the active screen working area (`0.2`–`1.0`). |
| `MessageDialog.MaxHeightFraction` | `0.9` | Max initial height as a fraction of the active screen working area (`0.2`–`1.0`). |
| `MessageDialog.DefaultFont` | `SystemFonts.MessageBoxFont` | Default dialog font. Setting `null` reverts to the system message box font. Callers retain ownership of custom `Font` instances. |

## Building

Targets **.NET Framework 4.8** (`x86`). Outputs a standalone **`~26 KB`** (`26,624` bytes) Release executable at `EnhancedDialog\bin\Release\EnhancedDialog.exe` with no external NuGet dependencies.

Open `EnhancedDialog.sln` in Visual Studio, or build from the command line:

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe EnhancedDialog.sln /p:Configuration=Release
```
