# Paint Wheel

A client-side [tModLoader](https://github.com/tModLoader/tModLoader) mod that puts a colour picker on
your paint tools. Hold a Paintbrush, Paint Roller or Paint Scraper, right click, flick toward a
colour and let go. Every stroke after that uses that paint, with no inventory shuffling.

- **Author:** SugarDark
- **Version:** 1.2.3
- **Side:** Client

## Installing

Subscribe on the Steam Workshop, or put the built `.tmod` in `Terraria/tModLoader/Mods` and enable
it. It is client side only, so it works on any server.

## Quick start

1. Hold a paint tool and hold **right click**.
2. Flick toward a colour and let go. Letting go near the centre cancels.
3. Paint as normal.

Prefer clicking? Set **Right click behaviour → Click to open** in the config. With the inventory
open, the picker opens only while a paint tool, or a block or wall selected on the hotbar, is in hand.

## Features

- **Three shapes:** a Wheel, a Bar or a Grid.
- **Real colours:** swatches fade as a stack runs low, and a paint you run out of keeps its place,
  struck through.
- **Paging** with the arrows or the scroll wheel. Number keys `1`–`0` pick the first ten swatches.
- **Gamepad:** the right stick points.
- **Coatings:** Illuminant and Echo sit on the bottom row; click again to remove. With a paint and a
  coating picked, each stroke applies whichever one the tile is missing.
- **Paint both halves:** lets the brush and the roller each paint blocks and walls.
- **No paint:** place blocks bare without unequipping anything.
- **Paint Sprayer support**, plus a setting that grants its effect.
- **Eyedropper:** copies the paint off a tile, a wall or an inventory slot.
- **Feedback:** a small mark by the cursor, and messages like "Out of Red Paint" or "Paint tool
  needed" when something can't happen.

## Keybinds

All start unbound; set them in **Settings → Controls**. Right click opens the picker without any.

| Action | What it does |
| --- | --- |
| Open Paint Wheel | Opens the picker. Hold it, or tap to leave the picker open. |
| Paint Eyedropper | Copies the paint under the cursor. |
| Swap To Previous Paint | Flips between your last two paints. |
| Previous / Next Palette | Steps through your palettes. |
| Previous / Next Paint | Steps through the current palette. |
| Toggle Scrape Mode | Enters or leaves scrape mode. |
| Toggle No Paint | Switches bare blocks on or off. |
| Swap Brush And Roller | Trades the tool in your hand. |
| Toggle Paint Blocks And Walls | Switches paint-both on or off. |

With *Only while holding a paint tool* on (the default), the keys work only with a paint tool, or a
block with the Paint Sprayer, in hand.

## Palettes

Click the centre of the wheel, or the palette name above it, to open the palette board.

- The pills along the top switch palettes. **"Everything you own"** is always first and fills itself.
- Click a paint to add or remove it. Paints in the palette have gold frames.
- **+** makes a new palette, the **bin** deletes one (click twice), the **brush** renames it and **X**
  goes back.

Palettes can also be edited in the config. Your choice is remembered per character.

## Scrape mode

Click the scraper button on the bottom row to choose what the scraper strips: **Blocks only**,
**Walls only**, **Blocks and walls** (vanilla), or **Coatings only**. The middle disc goes back to
the colours. Scrape mode takes a Paint Scraper into your hand, and leaving puts back what you held,
even after a reload.

## Settings

Find them under **Settings → Mod Configuration → Paint Wheel**. The front page covers language,
right click, the paint tool restriction, sounds, the picker shape and palettes. Sizes, the supply
readout and the advanced options have their own pages. Worth knowing in Advanced:

- **Paint override method:** *Detour* (default, never touches your inventory) or *Inventory swap*, a
  fallback for mod conflicts.
- **Use any paint when the choice runs out:** off by default, so painting stops rather than spending
  another colour.
- **Paint blocks as you place them:** grants the Paint Sprayer's effect.

## Languages

English, German, Spanish, French, Italian, Polish, Portuguese, Russian and Chinese follow your game
language. Filipino is chosen in the config, since Terraria has no Filipino setting.

## Compatibility

- Modded paint scrapers work automatically. Modded brushes and rollers can't, because vanilla
  hardcodes their ids.
- If another mod uses right click on paint tools, turn off *Open with right click* and use the
  keybind.
- Painting detours `Player.FindPaintOrCoating`, so the colour applied and the stack spent always
  match.

## Troubleshooting

- **Nothing gets painted:** your chosen paint may be empty (its swatch is struck through).
- **Placed blocks aren't painted:** equip a Paint Sprayer and check its builder toggle, or turn on
  *Paint blocks as you place them*.
- **Placed blocks get the coating but not the colour:** a placed block is painted only once, so
  brush over it for the colour.
- **"Paint Wheel hit an error…":** the mod switched its hook off. Details are in `client.log`;
  switching to *Inventory swap* may help.

## Building from source

Clone into exactly `ModSources/PaintWheel`, because the project imports `../tModLoader.targets`.
`build.txt` isn't tracked, so create it:

```
displayName = Paint Wheel
author = SugarDark
version = 1.2.3
side = Client

buildIgnore = README.md, tools/*, Properties/*
```

Then build from **Mod Sources** in game. Before a release, run `python3 tools/checkloc.py` to check
the translations.

## License

[Mozilla Public License 2.0](LICENSE). Copyright (c) 2026 Ian Dal (SugarDark)
