# TakinProfit.UnpluginIcons.IconParkTwotone

Fable bindings for [IconParkTwotone](https://icon-sets.iconify.design/icon-park-twotone/) icons (1944 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.IconParkTwotone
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
open TakinProfit.UnpluginIcons.IconParkTwotone

// app-switch
IconParkTwotone.appSwitch()
IconParkTwotone.appSwitch(width = "2em", color = "blue")

// application-one
IconParkTwotone.applicationOne()
IconParkTwotone.applicationOne(width = "2em", color = "blue")

// asterisk
IconParkTwotone.asterisk()
IconParkTwotone.asterisk(width = "2em", color = "blue")

```

## Available Icons

This package includes 1944 icons. Browse all icons at:
https://icon-sets.iconify.design/icon-park-twotone/
