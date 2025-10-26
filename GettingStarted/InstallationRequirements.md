# ASP.NET Core Web API - Pre-Installation Requirements

## Required Software (Must Install Before Class)

### 1. Visual Studio Code

- Download: https://code.visualstudio.com/download
- Choose the correct version for your operating system
- **Important:** During installation, check "Add to PATH" option

### 2. .NET 8 SDK

- Download: https://dotnet.microsoft.com/en-us/download
- Install .NET 8 SDK (LTS version)
- Verify installation by running: `dotnet --version`

### 3. VS Code Extensions (Install from VS Code Marketplace)

Required:

- **C# Dev Kit** (by Microsoft)
  - This will automatically install:
    - C# extension
    - IntelliCode for C# Dev Kit
    - .NET Runtime Install Tool

Optional but Recommended:

- **Thunder Client** (REST API client)
- **EditorConfig for VS Code**

### 4. Additional Tools (Optional)

- **Postman** - API testing tool
  - Download: https://www.postman.com/downloads/
- **HttpRepl** - Command-line API testing tool

  - Install via command: `dotnet tool install -g Microsoft.dotnet-httprepl`

- **Windows Terminal** (Windows 10+ only)
  - Better terminal experience
  - Available in Microsoft Store

## Verification Steps

After installation, verify your setup:

1. Open terminal/command prompt
2. Run: `dotnet --version`
   - Expected output: 8.x.xxx
3. Run: `dotnet --list-sdks`
   - Should show .NET 8 SDK installed
4. Open VS Code and verify C# Dev Kit extension is active

## Internet Requirements

- Installation requires internet connection
- During class, internet may not be available
- All necessary packages will be cached after first project creation

## Troubleshooting

If `dotnet` command is not recognized:

- Restart your terminal/computer
- Check if .NET SDK is added to PATH
- Reinstall .NET SDK with administrator privileges
