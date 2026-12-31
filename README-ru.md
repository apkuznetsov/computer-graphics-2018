# Компьютерная графика — интерактивные браузерные демо-версии

[English](README.md) | [Русский](README-ru.md)

[![build](https://github.com/apkuznetsov/computer-graphics-2018/actions/workflows/build.yml/badge.svg?branch=master)](https://github.com/apkuznetsov/computer-graphics-2018/actions/workflows/build.yml)
![C#](https://img.shields.io/badge/C%23-178600)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD3)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.6.1-512BD3)
![Blazor](https://img.shields.io/badge/Blazor-WASM-512BD3)

Три классические лабы по компьютерной графике, которые работают прямо в браузере — без установки и
без бэкенда. Это Blazor WebAssembly-порты курсовых работ 2018 года (лабы 2–4 курса по компьютерной
графике); исходники оригинальных C# WinForms-приложений лежат в этом же репозитории.

**Живые демо:** [Лаба 2 — фрактальные деревья](https://apkuznetsov.github.io/computer-graphics-2018/lab-02-fractal-trees/) ·
[Лаба 3 — построение фигур](https://apkuznetsov.github.io/computer-graphics-2018/lab-03-painting/) ·
[Лаба 4 — обработка изображений](https://apkuznetsov.github.io/computer-graphics-2018/lab-04-image-processing/)

Каждое демо открывается на главной странице-заглушке — нажмите **Demo** в боковом меню. В каждом
демо есть переключатель интерфейса **EN/RU**.

## Что это

| Лаба | Алгоритмы (порт с оригинала 2018 года) | Живое демо | Desktop-оригинал |
|---|---|---|---|
| 02 — фрактальные деревья | L-система (`F → F[+FF][-FF]F[-F][+F]F`, черепашка 36°), отрисовка в SVG | [открыть](https://apkuznetsov.github.io/computer-graphics-2018/lab-02-fractal-trees/) | `02-fractal-trees/` |
| 03 — построение фигур | Прямая и окружность Брезенхема, кривая Лиссажу, кисть, заливка в двух режимах | [открыть](https://apkuznetsov.github.io/computer-graphics-2018/lab-03-painting/) | `03-painting/` |
| 04 — обработка изображений | Оттенки серого по BT.601, пороговая монохромизация, детектор границ, экспорт в JPEG | [открыть](https://apkuznetsov.github.io/computer-graphics-2018/lab-04-image-processing/) | `04-image-processing/` |

Режим заливки переключается в интерфейсе: **Classic** воспроизводит алгоритм 2018 года вместе с его
задокументированными ограничениями (не закрашивает 0-ю строку/колонку и последнюю кайму);
**Safe** — итеративный вариант, корректно работающий с реальными границами холста.

## Зачем

Оригиналы 2018 года были WinForms-приложениями только под Windows. Этот репозиторий портирует их в
браузер, сохраняя верность алгоритмам: перенесённый код находится в общей библиотеке
(`web/Web.Core`), покрыт 39 тестами xUnit, собирается и тестируется в CI и публикуется на GitHub
Pages. Папки WinForms остаются как архив курса — те же алгоритмы, оригинальный интерфейс.

## Быстрый старт

1. **Просто откройте** любое демо выше. На сервере ничего не выполняется: в лабе 4
   изображения декодируются и обрабатываются прямо в браузере — они не покидают вашу машину.
2. **Проверка веб-стека локально одной командой** (нужны .NET SDK 10, python3 и curl):

   ```bash
   scripts/smoke.sh
   ```

   Она выполняет restore, build, тесты (гейт: ≥ 39), publish всех трёх демо, статическую раздачу и
   проверку каждой страницы.
3. **Только тесты:**

   ```bash
   dotnet test web/Web.slnx
   ```

4. **Desktop-оригиналы:** откройте файлы `Lab2.sln` / `Lab3.sln` / `Lab4.sln` в их папках через
   Visual Studio на Windows (классические проекты .NET Framework 4.6.1, русский интерфейс; каждая
   папка — отдельное решение).

## Пример запуска

Лаба 4 от начала до конца (все шаги — на клиенте):

```mermaid
sequenceDiagram
    participant U as Пользователь (браузер)
    participant B as Страница Demo (C# / WASM)
    participant J as JS-интероп (canvas)
    U->>J: Выбрать изображение (≤ 12 МБ)
    J->>J: декодирование в RGBA-пиксели
    J-->>B: пиксели
    U->>B: алгоритм + порог, Применить
    B->>B: ImageOps.Grayscale / Monochrome / DetectEdges
    B->>J: отрисовать результат на canvas
    U->>J: Сохранить JPEG (загрузка браузером)
```

Лаба 2: переместите ползунок **Шаг** (в браузере 0–4; в оригинале — до 7), выберите длину отрезка и
нажмите **Построить** — L-система развернётся, а отрезки черепашки отрисуются в SVG.
Лаба 3: рисуйте инструментами «кисть / прямая / окружность / кривая», затем выберите **Заливка** и
сравните режимы Classic и Safe; сохраните холст кнопкой **Сохранить PNG**.

## Архитектура

```mermaid
flowchart LR
    subgraph apps["Blazor WebAssembly-приложения (net10.0)"]
        FT["Web.FractalTrees<br/>(лаба 02)"]
        PA["Web.Painting<br/>(лаба 03)"]
        IP["Web.ImageProcessing<br/>(лаба 04)"]
    end
    subgraph core["web/Web.Core — перенесённые алгоритмы"]
        LS["L-systems<br/>Grammar, Turtle"]
        RA["Raster<br/>RasterDrawing, FloodFill"]
        IM["Imaging<br/>PixelImage, ImageOps"]
    end
    FT --> LS
    PA --> RA
    PA --> IM
    IP --> IM
    TESTS["Web.Core.Tests (xUnit)"] --> core
    FT --> SVG["SVG-путь"]
    PA --> PJ["paintInterop.js → canvas"]
    IP --> IJ["imageInterop.js → canvas"]
    core --> Loc["Ui/Loc — строки EN/RU"]
```

Пуши в `master` запускают `.github/workflows/build.yml`: job `web` выполняет `dotnet test
web/Web.slnx`; job `deploy` публикует три приложения на GitHub Pages (лендинг + по подпапке на
лабу).

## Маршруты и доступ

Демо — статические клиентские приложения: серверного API нет, аутентификации и ролей тоже.

| URL / маршрут | Что отдаётся | Требуемые права |
|---|---|---|
| `/computer-graphics-2018/` | лендинг со ссылками на демо | нет (публично) |
| `/computer-graphics-2018/lab-02-fractal-trees/` | оболочка лабы 2, главная страница | нет (публично) |
| `/computer-graphics-2018/lab-03-painting/` | оболочка лабы 3, главная страница | нет (публично) |
| `/computer-graphics-2018/lab-04-image-processing/` | оболочка лабы 4, главная страница | нет (публично) |
| маршрут приложения `demo` | экран лабы (открывается через боковое меню) | нет — клиентский маршрут; GitHub Pages не отдаёт такой URL напрямую |
| маршрут приложения `not-found` | страница «Not Found» | нет |

## Структура проекта

```text
├── 02-fractal-trees/          # оригинал лабы 2 — WinForms, .NET FW 4.6.1
├── 03-painting/               # оригинал лабы 3 — WinForms, .NET FW 4.6.1
├── 04-image-processing/       # оригинал лабы 4 — WinForms, .NET FW 4.6.1
├── web/
│   ├── Web.slnx               # одно решение браузерной части
│   ├── Web.Core/              # перенесённые алгоритмы: Lsystems, Raster, Imaging, Ui (EN/RU)
│   ├── Web.FractalTrees/      # Blazor WASM-демо лабы 02
│   ├── Web.Painting/          # Blazor WASM-демо лабы 03
│   ├── Web.ImageProcessing/   # Blazor WASM-демо лабы 04
│   └── Web.Core.Tests/        # тесты xUnit для Web.Core (39 тестов)
├── scripts/smoke.sh           # полная локальная проверка одной командой
├── .github/workflows/build.yml# CI: сборка и тесты веба, публикация демо на GitHub Pages
└── about/                     # экранные записи курса 2018 года (архив)
```

Корневого решения для desktop-папок нет; каждое `.sln` открывается независимо.

## Архив курса (2018)

Экранные записи оригинальных прогонов курса 2018 года — сохранены без изменений. **Это записи
desktop-приложений на WinForms того времени, а не текущих сборок.**

### Отрисовка фрактальных деревьев

![](about/02-fractal-trees.gif)

### Алгоритмы построения и закрашивания геометрических фигур

![](about/03-painting.gif)

### Алгоритмы обработки изображений

![](about/04-image-processing.gif)

## Лицензия

Apache-2.0 — см. [LICENSE](LICENSE) и [NOTICE](NOTICE). Copyright 2018–2026 Andrey Kuznetsov.
