# TakinProfit.UnpluginIcons.SimpleIcons

Fable bindings for [SimpleIcons](https://icon-sets.iconify.design/simple-icons/) icons (3364 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.SimpleIcons
```

## Vite Configuration

Ensure unplugin-icons is configured in your `vite.config.ts`:

```typescript
import Icons from 'unplugin-icons/vite'

export default {
  plugins: [
    Icons({
      compiler: 'solid', // or 'react', 'vue3', etc.
      autoInstall: true
    })
  ]
}
```

## Usage

```fsharp
open TakinProfit.UnpluginIcons.SimpleIcons

// 1001tracklists
SimpleIcons._1001tracklists()
SimpleIcons._1001tracklists(width = "2em", color = "blue")

// 1and1
SimpleIcons._1and1()
SimpleIcons._1and1(width = "2em", color = "blue")

// 1dot1dot1dot1
SimpleIcons._1dot1dot1dot1()
SimpleIcons._1dot1dot1dot1(width = "2em", color = "blue")

```

## Available Icons

This package includes 3364 icons. Browse all icons at:
https://icon-sets.iconify.design/simple-icons/
