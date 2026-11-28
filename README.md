# Paint Application

A simple desktop drawing application inspired by Microsoft Paint, developed using C# and WPF.

## Features

- **Drawing** — draw freely on the canvas.
- **Color Picker** — choose custom colors for drawing.
- **Eyedropper** — pick a color directly from the canvas.
- **Fill Tool** — fill areas with the selected color.
- **Eraser** — erase parts of your drawing.
- **Selection Tool** — select strokes on the canvas.
- **Undo** — remove the last stroke.
- **Clear Canvas** — clear the entire drawing.
- **Brush Thickness** — adjust the drawing thickness.
- **Save Image** — save your artwork as a PNG file.
- **Open Image** — open PNG and JPG images as a canvas background.

## Technologies

- C#
- .NET 8
- WPF (Windows Presentation Foundation)
- Extended WPF Toolkit

## Getting Started

### Run the application

1. Download or clone this repository.
2. Open the `Publish` folder.
3. Run `paint.exe`.

The published application is built for Windows x64 and includes the required .NET runtime.

### Run from source code

1. Clone the repository:

   ```bash
   git clone https://github.com/pastydyal/Paint.git
   ```

2. Open `paint.sln` in Visual Studio.
3. Restore NuGet packages if needed.
4. Build and run the project.

## Project Structure

```text
Paint/
├── Cursors/       # Custom tool cursors
├── Resources/     # Toolbar icons
├── Publish/       # Standalone application
├── App.xaml
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── paint.csproj
└── paint.sln
```

## Platform

Windows 10/11 (64-bit).

---

Developed as a C# desktop application project.