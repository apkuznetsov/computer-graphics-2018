# Computer Graphics — Interactive Browser Demos

[English](README.md) | [Русский](README-ru.md)

[![build](https://github.com/apkuznetsov/computer-graphics-2018/actions/workflows/build.yml/badge.svg?branch=master)](https://github.com/apkuznetsov/computer-graphics-2018/actions/workflows/build.yml)
![C#](https://img.shields.io/badge/C%23-178600)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD3)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.6.1-512BD3)
![Blazor](https://img.shields.io/badge/Blazor-WASM-512BD3)

Three classic computer-graphics labs that run entirely in the browser — no installation, no backend.
They are Blazor WebAssembly ports of my 2018 coursework (labs 2–4 of a computer graphics course);
the original C# WinForms sources ship in the same repository.

**Live demos:** [Lab 2 — Fractal trees](https://apkuznetsov.github.io/computer-graphics-2018/lab-02-fractal-trees/) ·
[Lab 3 — Painting](https://apkuznetsov.github.io/computer-graphics-2018/lab-03-painting/) ·
[Lab 4 — Image processing](https://apkuznetsov.github.io/computer-graphics-2018/lab-04-image-processing/)

Each demo opens on a placeholder home page; click **Demo** in the sidebar to start. Every demo has an
**EN/RU** interface switch.

## What this is

| Lab | Algorithms (ported from the 2018 original) | Live demo | Desktop original |
|---|---|---|---|
| 02 — Fractal trees | L-system grammar (`F → F[+FF][-FF]F[-F][+F]F`, 36° turtle), SVG rendering | [open](https://apkuznetsov.github.io/computer-graphics-2018/lab-02-fractal-trees/) | `02-fractal-trees/` |
| 03 — Painting | Bresenham line and circle, Lissajous curve, brush, flood fill in two modes | [open](https://apkuznetsov.github.io/computer-graphics-2018/lab-03-painting/) | `03-painting/` |
| 04 — Image processing | BT.601 grayscale, monochrome thresholding, edge detection, JPEG export | [open](https://apkuznetsov.github.io/computer-graphics-2018/lab-04-image-processing/) | `04-image-processing/` |

Flood fill is switchable in the UI: **Classic** reproduces the 2018 algorithm, including its documented
limitation that row/column 0 and the last border are never filled; **Safe** is an iterative variant
that respects the real canvas edges.

## Why

The 2018 originals were Windows-only WinForms apps. This repository ports them to the browser while
keeping the algorithms faithful: the ported code lives in one shared library (`web/Web.Core`), is
covered by 39 xUnit tests, builds and tests in CI, and is deployed to GitHub Pages. The WinForms folders
stay as the course archive — same algorithms, original UI.

## Quickstart

1. **Just try it** — open any of the live demos above. Nothing runs server-side: in Lab 4, images are decoded
   and processed entirely in your browser — they never leave your machine.
2. **Verify the web stack locally with one command** (requires the .NET 10 SDK, python3 and curl):

   ```bash
   scripts/smoke.sh
   ```

   It restores, builds, runs the test suite (gate: ≥ 39 tests), publishes all three demos, serves
   them statically and probes each page.
3. **Tests only:**

   ```bash
   dotnet test web/Web.slnx
   ```

4. **Desktop originals:** open the `Lab2.sln` / `Lab3.sln` / `Lab4.sln` files in their folders with
   Visual Studio on Windows (old-style .NET Framework 4.6.1 projects, Russian UI; each folder is a
   separate solution).

## Example run

Lab 4 end to end (all steps client-side):

```mermaid
sequenceDiagram
    participant U as User (browser)
    participant B as Demo page (C# / WASM)
    participant J as JS interop (canvas)
    U->>J: Choose image (≤ 12 MB)
    J->>J: decode to RGBA pixels
    J-->>B: pixels
    U->>B: pick algorithm + threshold, Apply
    B->>B: ImageOps.Grayscale / Monochrome / DetectEdges
    B->>J: draw result on canvas
    U->>J: Save JPEG (browser download)
```

Lab 2: move the **Step** slider (0–4 in the browser; the desktop original allowed up to 7), pick the
segment length, press **Build** — the L-system expands and the turtle's segments render as SVG.
Lab 3: draw with brush/line/circle/curve tools, then pick **Fill** and compare Classic vs Safe modes;
save the canvas with **Save PNG**.

## Architecture

```mermaid
flowchart LR
    subgraph apps["Blazor WebAssembly apps (net10.0)"]
        FT["Web.FractalTrees<br/>(lab 02)"]
        PA["Web.Painting<br/>(lab 03)"]
        IP["Web.ImageProcessing<br/>(lab 04)"]
    end
    subgraph core["web/Web.Core — ported algorithms"]
        LS["L-systems<br/>Grammar, Turtle"]
        RA["Raster<br/>RasterDrawing, FloodFill"]
        IM["Imaging<br/>PixelImage, ImageOps"]
    end
    FT --> LS
    PA --> RA
    PA --> IM
    IP --> IM
    TESTS["Web.Core.Tests (xUnit)"] --> core
    FT --> SVG["SVG path"]
    PA --> PJ["paintInterop.js → canvas"]
    IP --> IJ["imageInterop.js → canvas"]
    core --> Loc["Ui/Loc — EN/RU strings"]
```

Pushes to `master` trigger `.github/workflows/build.yml`: the `web` job runs `dotnet test
web/Web.slnx`; the `deploy` job publishes the three apps and ships them to GitHub Pages (landing
page + one subfolder per lab).

## Routes and access

The demos are static client-side apps: no server API, no authentication, no roles.

| URL / route | Serves | Required rights |
|---|---|---|
| `/computer-graphics-2018/` | landing page with demo links | none (public) |
| `/computer-graphics-2018/lab-02-fractal-trees/` | Lab 2 app shell, Home page | none (public) |
| `/computer-graphics-2018/lab-03-painting/` | Lab 3 app shell, Home page | none (public) |
| `/computer-graphics-2018/lab-04-image-processing/` | Lab 4 app shell, Home page | none (public) |
| in-app route `demo` | the lab screen (reached via sidebar) | none — client-side route; GitHub Pages does not serve it as a URL |
| in-app route `not-found` | fallback page | none |

## Project structure

```text
├── 02-fractal-trees/          # Lab 2 original — WinForms, .NET FW 4.6.1
├── 03-painting/               # Lab 3 original — WinForms, .NET FW 4.6.1
├── 04-image-processing/       # Lab 4 original — WinForms, .NET FW 4.6.1
├── web/
│   ├── Web.slnx               # one solution for the browser side
│   ├── Web.Core/              # ported algorithms: Lsystems, Raster, Imaging, Ui (EN/RU)
│   ├── Web.FractalTrees/      # Blazor WASM demo for lab 02
│   ├── Web.Painting/          # Blazor WASM demo for lab 03
│   ├── Web.ImageProcessing/   # Blazor WASM demo for lab 04
│   └── Web.Core.Tests/        # xUnit tests for Web.Core (39 tests)
├── scripts/smoke.sh           # full local check in one command
├── .github/workflows/build.yml# CI: build + test web, deploy demos to GitHub Pages
└── about/                     # 2018 course screen recordings (archive)
```

Desktop folders have no root solution; each `.sln` opens independently.

## Course archive (2018)

Screen recordings from the original 2018 course runs, kept as-is. **These show the desktop
WinForms apps of that time — they are not recordings of the current builds.**

### Fractal tree rendering

![](about/02-fractal-trees.gif)

### Algorithms for drawing and filling geometric figures

![](about/03-painting.gif)

### Image processing algorithms

![](about/04-image-processing.gif)

## License

Apache-2.0 — see [LICENSE](LICENSE) and [NOTICE](NOTICE). Copyright 2018–2026 Andrey Kuznetsov.
