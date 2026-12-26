# .NET MAUI: on Windows a ToolbarItem with a badge and no icon shows its text twice

Reported as [dotnet/maui#42505](https://github.com/dotnet/maui/issues/42505).

```csharp
var item = new ToolbarItem { Text = "Notes", BadgeText = "3" };
```

| With a badge (text twice) | Without a badge | With a file icon too |
| --- | --- | --- |
| ![](pictures/badge.png) | ![](pictures/no-badge.png) | ![](pictures/icon.png) |

## Run it

On Windows, with the .NET MAUI Windows workload:

```sh
dotnet run
```

## Results

| Case | Item | Texts "Notes" on screen (UI Automation) |
| --- | --- | --- |
| `text-badge` | `BadgeText = "3"` | **2** |
| `text-dot` | `BadgeText = ""` | **2** |
| `text-no-badge` | no badge | 1 |
| `icon-badge` | `BadgeText = "3"` and a file icon | 1 |

The extra copy sits in the button's icon slot, which scales its content down. The badge shrinks with it: it is drawn 6.7 wide, against 10.7 on a file icon (the dot: 1.7).

CI runs (green only when every case matches):

- [11.0.20](https://github.com/TheCodeTraveler/maui-windows-badge-shows-text-twice-repro/actions/runs/51903370237): a bug, a control and a workaround job.
- [main, `12.0.0-ci.main.26625.7` (562b128)](https://github.com/TheCodeTraveler/maui-windows-badge-shows-text-twice-repro/actions/runs/51903409274): same results.
- [11.0.0 and 11.0.10](https://github.com/TheCodeTraveler/maui-windows-badge-shows-text-twice-repro/actions/runs/51903413399): the text is there twice on both.

## Why

For an item without an icon that has a badge, MAUI sets the button's `Content` to a `Grid` with a new `TextBlock` of the item's `Text` and the `InfoBadge`. The button's `Label` is also bound to `Text`, so both show.

Tried with: .NET SDK 11.0.101, workload set 11.0.100.1, Microsoft.Maui.Controls 11.0.20, unpackaged, Windows Server 2025 (GitHub `windows-latest`), at 100% scaling.
