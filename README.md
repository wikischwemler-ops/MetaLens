# MetaLens

MetaLens is a Windows program that shows what the file system knows about a file: name, path, size, times, attributes and a format guess from the file signature. Creation, access and write times and the read-only attribute can be changed after a preview and a confirmation. The content of the file is never touched.

![MetaLens: the whole window with an opened file](docs/images/hauptfenster.png)

## Key points

- Open a file with the picker or by drag and drop
- See the changes before they are written; on an error the old values are restored
- Unknown formats are shown as unknown, not guessed from the extension
- Metadata inside files (EXIF, PDF, Office) is not read or edited yet

## Build and run

Requires the .NET 10 SDK.

```powershell
dotnet run --project src\MetaLens.Desktop
dotnet test tests\MetaLens.Core.Tests
```

The icon is drawn by `dotnet run --project tools\MetaLens.IconGenerator -- src\MetaLens.Desktop\Assets\MetaLens.ico`.
