# TakinProfit.UnpluginIcons.LineMd

Fable bindings for [LineMd](https://icon-sets.iconify.design/line-md/) icons (1091 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.LineMd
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
open TakinProfit.UnpluginIcons.LineMd

// account
LineMd.account()
LineMd.account(width = "2em", color = "blue")

// account-add
LineMd.accountAdd()
LineMd.accountAdd(width = "2em", color = "blue")

// account-alert
LineMd.accountAlert()
LineMd.accountAlert(width = "2em", color = "blue")

```

## Available Icons

This package includes 1091 icons. Browse all icons at:
https://icon-sets.iconify.design/line-md/
