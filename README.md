# TradingChart

A professional-grade trading charting platform built with .NET 8 and Avalonia UI, featuring a TradingView-inspired dark theme, docking panel layout, and real-time chart rendering.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4) ![Avalonia UI](https://img.shields.io/badge/Avalonia-11.2.3-8B44AC) ![License](https://img.shields.io/badge/license-proprietary-lightgrey)

## Features

- **Custom Chart Rendering** — SkiaSharp-powered candlestick charts with crosshair, grid lines, price/time axes
- **Docking Layout** — Rearrangeable panels (Watchlist, Order Book, Signal Log, Broker Panel) via Dock.Avalonia
- **TradingView Dark Theme** — Full color system with market colors, accent tones, and styled controls
- **Authentication** — Local user accounts with BCrypt password hashing and LiteDB storage
- **Broker Adapters** — Simulated broker included; Interactive Brokers adapter scaffolded
- **Signal Strategies** — Pluggable signal strategy framework
- **Workspace Management** — Save/restore panel layouts and workspaces

## Architecture

```
TradingChart.sln
├── src/
│   ├── TradingChart.Domain          # Models, enums, value objects (no dependencies)
│   ├── TradingChart.Application     # Interfaces, services, DTOs, strategies
│   ├── TradingChart.Infrastructure  # Broker adapters, LiteDB repos, DI setup
│   └── TradingChart.UI             # Avalonia MVVM app, views, themes, rendering
└── tests/
    ├── TradingChart.Domain.Tests
    ├── TradingChart.Application.Tests
    └── TradingChart.Infrastructure.Tests
```

## Tech Stack

| Layer | Technologies |
|-------|-------------|
| Framework | .NET 8, C# 12 |
| UI | Avalonia UI 11, ReactiveUI, Dock.Avalonia |
| Rendering | SkiaSharp |
| Data | LiteDB, System.Reactive (Rx.NET) |
| DI | Microsoft.Extensions.DependencyInjection |
| Logging | Serilog (console + rolling file) |
| Security | BCrypt.Net-Next |

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build & Run

```bash
dotnet restore TradingChart.sln
dotnet build TradingChart.sln
dotnet run --project src/TradingChart.UI
```

### Default Credentials

On first launch, a default user is seeded:

| Username | Password |
|----------|----------|
| admin | Admin123! |

### Run Tests

```bash
dotnet test TradingChart.sln
```

## Application Layout

The main window uses a dockable panel system:

- **Center** — Chart documents, Strategy Lab
- **Left** — Watchlist
- **Right** — Order Book
- **Bottom** — Signal Log, Broker Panel

Layouts are persisted to `%AppData%/TradingChart/layout.json`.

## Logging

Logs are written to `%AppData%/TradingChart/Logs/` as rolling files and to the console.

## Startup Flow

1. AppData directories are created
2. DI container is built and default user is seeded
3. Avalonia launches the main window
4. Simulated broker auto-connects
5. Default instrument: NQ, 1-minute candles
