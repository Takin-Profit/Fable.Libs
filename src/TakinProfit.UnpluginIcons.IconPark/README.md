# TakinProfit.UnpluginIcons.IconPark

Fable bindings for [IconPark](https://icon-sets.iconify.design/icon-park/) icons (2658 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.IconPark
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
open TakinProfit.UnpluginIcons.IconPark

// ad-product
IconPark.adProduct()
IconPark.adProduct(width = "2em", color = "blue")

// api-app
IconPark.apiApp()
IconPark.apiApp(width = "2em", color = "blue")

// app-switch
IconPark.appSwitch()
IconPark.appSwitch(width = "2em", color = "blue")

```

## Available Icons

This package includes 2658 icons. Browse all icons at:
https://icon-sets.iconify.design/icon-park/
