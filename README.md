# Task Manager

A small desktop to-do app: a React interface running inside a C# / WPF window.
It was my first step in connecting React and C# before building [IndusDesk Monitor](https://github.com/G-BYTYQI/csharp-wpf-react-opcua-indusdesk).

## Features

- Add and delete tasks
- Tasks are saved in a JSON file, so they are still there after a restart

## How it works

```mermaid
flowchart LR
    A[React interface] <-- JSON messages --> B[C# / WPF app]
    B --> C[(tasks.json)]
```

React handles the display. C# receives the messages through WebView2, then reads and writes the tasks.

## Built with

C# · .NET 8 · WPF · WebView2 · React · Vite

## Run it

You need Windows, the .NET 8 SDK and Node.js.

1. Start the interface:

   ```bash
   cd DesktopUI/desktopUI
   npm install
   npm run dev
   ```

2. Open `DesktopHost/DesktopHost.sln` in Visual Studio and run it.
