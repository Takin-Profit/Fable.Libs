# TakinProfit.UnpluginIcons.IconParkOutline

Fable bindings for [IconParkOutline](https://icon-sets.iconify.design/icon-park-outline/) icons (2658 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.IconParkOutline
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
open TakinProfit.UnpluginIcons.IconParkOutline

// ad-product
IconParkOutline.adProduct()
IconParkOutline.adProduct(width = "2em", color = "blue")

// api-app
IconParkOutline.apiApp()
IconParkOutline.apiApp(width = "2em", color = "blue")

// app-switch
IconParkOutline.appSwitch()
IconParkOutline.appSwitch(width = "2em", color = "blue")

```

## Available Icons

This package includes 2658 icons. Browse all icons at:
https://icon-sets.iconify.design/icon-park-outline/
