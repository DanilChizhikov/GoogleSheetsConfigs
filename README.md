# GoogleSheetsConfigs
[![Unity Version](https://img.shields.io/badge/unity-2022.3+-000.svg)](https://unity3d.com/get-unity/download/archive)

A Unity package that simplifies downloading and managing game configuration data from Google Sheets. Easily sync your game's configuration with Google Sheets and automatically generate strongly-typed configuration assets in Unity.

## Table of Contents
- [Getting Started](#getting-started)
    - [Prerequisites](#prerequisites)
    - [Manual Installation](#manual-installation)
    - [UPM Installation](#upm-installation)
- [Features](#features)
- [Configuration](#configuration)
  - [Google Cloud Setup](#google-cloud-setup)
  - [Settings](#settings)
- [Creating Configurations](#creating-configurations)
- [Advanced Usage](#advanced-usage)
  - [Custom Validation](#custom-validation)
  - [Custom Converters](#custom-converters)
- [License](#license)

## Getting Started

### Prerequisites
- [GIT](https://git-scm.com/downloads)
- [Unity](https://unity.com/releases/editor/archive) 2022.3+

### Manual Installation
1. Download the .unitypackage from the [releases](https://github.com/DanilChizhikov/Extensions/releases/) page.
2. Import com.dtech.google-sheets-configs.x.x.x.unitypackage into your project.

### UPM Installation
1. Open the manifest.json file in your project's Packages folder.
2. Add the following line to the dependencies section:
    ```json
    "com.dtech.google-sheets-configs": "https://github.com/DanilChizhikov/GoogleSheetsConfigs.git",
    ```
3. Unity will automatically import the package.

If you want to set a target version, GoogleSheetsConfigs uses the `v*.*.*` release tag so you can specify a version like #v0.1.0.

For example `https://github.com/DanilChizhikov/GoogleSheetsConfigs.git#v0.1.0`.

## Features

- Download and parse Google Sheets data into strongly-typed C# objects
- Editor tools for easy setup and management
- Support for custom data converters

## Configuration
### Google Cloud Setup
1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a new project or select an existing one
3. Enable the Google Sheets API
4. Create OAuth 2.0 credentials (OAuth client ID)
5. Download the credentials JSON file

### Settings
In the `GoogleSheetSettings` asset, configure:
- **Application Name**: Your application name
- **User Name**: Your application client name
- **Client ID**: Your application client id
- **Project ID**: Your application project id
- **Client Secret**: Your application client secret

## Creating Configurations
1. **Define Data Model**
   Create a serializable class that represents your configuration data:
   ```csharp
   [System.Serializable]
   public class CharacterConfig
   {
       [Column("CharacterId")]
       public string CharacterId;
       [Column("DisplayName")]
       public string DisplayName;
       [Column("Health")]
       public int Health;
       [Column("Speed")]
       public float Speed;
   }
   ```

2. **Create ScriptableSheet**
   ```csharp
    public class CharacterConfigs : ScriptableSheet<CharacterConfig>
    {
    }
   ```

3. **Google Sheet Format**

   | CharacterId | DisplayName | Health | Speed |
   |-------------|-------------|--------|-------|
   | 1           | Hero        | 100    | 10    |
   | 2           | Villain     | 50     | 5     |

## Advanced Usage
### Custom Validation
Override the `ValidateConfigs` method in your `ScriptableSheet` class to add custom validation:

```csharp
[CreateAssetMenu(menuName = "Game/Character Configs"]
public class CharacterConfigs : ScriptableSheet
{
    protected override SheetConfigValidationResult ValidateConfigs(CharacterConfig[] configs)
    {
        foreach (var config in configs)
        {
            if (config.Health <= 0)
                return new SheetConfigValidationResult(false, $"Invalid health value for {config.CharacterId}");
        }
        
        return new SheetConfigValidationResult(true, string.Empty);
    }
}
```

### Custom Converters
You can create custom converters for complex types by implementing `ValueConverter`.

```csharp
using DTech.GoogleSheetsConfigs.Editor;

internal sealed class IntConverter : ValueConverter<int>
{
    public override object Convert(string input, Type type)
    {
        int.TryParse(input, out int result);
        return result;
    }
}
```


## License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.