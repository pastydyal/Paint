using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace paint
{
    public partial class MainWindow : Window
    {
        private bool isFillMode = false;
        private bool isEyedropperMode = false;

        public MainWindow()
        {
            InitializeComponent();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            myInkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            myInkCanvas.DefaultDrawingAttributes.Color = Colors.Black;
            myInkCanvas.DefaultDrawingAttributes.Width = thicknessSlider.Value;
            myInkCanvas.DefaultDrawingAttributes.Height = thicknessSlider.Value;

            myInkCanvas.Cursor = Cursors.Pen;
        }

        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            if (myInkCanvas.Strokes.Count > 0)
            {
                myInkCanvas.Strokes.RemoveAt(myInkCanvas.Strokes.Count - 1);
            }
        }

        private void InkMode_Click(object sender, RoutedEventArgs e)
        {
            isFillMode = false;
            myInkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            myInkCanvas.Cursor = Cursors.Pen;
        }

        private void Eyedropper_Click(object sender, RoutedEventArgs e)
        {
            isFillMode = false;
            isEyedropperMode = true;
            myInkCanvas.EditingMode = InkCanvasEditingMode.None;
            myInkCanvas.Cursor = new Cursor("Cursors/eyedropper.cur");
        }

        private void Fill_Click(object sender, RoutedEventArgs e)
        {
            isFillMode = true;
            myInkCanvas.EditingMode = InkCanvasEditingMode.None;
            myInkCanvas.Cursor = new Cursor("Cursors/fill.cur");
        }

        private void EraseByPoint_Click(object sender, RoutedEventArgs e)
        {
            isFillMode = false;
            myInkCanvas.EditingMode = InkCanvasEditingMode.EraseByPoint;
            myInkCanvas.Cursor = new Cursor("Cursors/eraser.cur");
        }

        private void SelectMode_Click(object sender, RoutedEventArgs e)
        {
            isFillMode = false;
            myInkCanvas.EditingMode = InkCanvasEditingMode.Select;
            myInkCanvas.Cursor = Cursors.Arrow;
        }
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            myInkCanvas.Strokes.Clear();
            myInkCanvas.Background = new SolidColorBrush(Colors.White);
        }

        private void colorPicker_SelectedColorChanged(object sender, RoutedPropertyChangedEventArgs<Color?> e)
        {
            if (e.NewValue.HasValue)
            {
                myInkCanvas.DefaultDrawingAttributes.Color = e.NewValue.Value;
            }
        }

        private void ThicknessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (myInkCanvas.DefaultDrawingAttributes != null)
            {
                myInkCanvas.DefaultDrawingAttributes.Width = e.NewValue;
                myInkCanvas.DefaultDrawingAttributes.Height = e.NewValue;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter = "PNG Files (*.png)|*.png"
            };
            if (dlg.ShowDialog() == true)
            {
                RenderTargetBitmap rtb = new RenderTargetBitmap(
                    (int)myInkCanvas.ActualWidth,
                    (int)myInkCanvas.ActualHeight,
                    96, 96, PixelFormats.Pbgra32);
                rtb.Render(myInkCanvas);

                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));

                using FileStream fs = new FileStream(dlg.FileName, FileMode.Create);
                encoder.Save(fs);
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg)|*.png;*.jpg"
            };
            if (dlg.ShowDialog() == true)
            {
                myInkCanvas.Strokes.Clear();
                ImageBrush brush = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(dlg.FileName)),
                    Stretch = Stretch.UniformToFill
                };
                myInkCanvas.Background = brush;
            }
        }

        private void myInkCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isEyedropperMode)
            {
                Point point = e.GetPosition(myInkCanvas);
                int x = (int)point.X;
                int y = (int)point.Y;

                RenderTargetBitmap rtb = new RenderTargetBitmap(
                    (int)myInkCanvas.ActualWidth,
                    (int)myInkCanvas.ActualHeight,
                    96, 96, PixelFormats.Pbgra32);
                rtb.Render(myInkCanvas);

                WriteableBitmap wb = new WriteableBitmap(rtb);
                Color pipetteColor = GetPixelColor(wb, x, y);

                // Устанавливаем выбранный цвет
                colorPicker.SelectedColor = pipetteColor;
                myInkCanvas.DefaultDrawingAttributes.Color = pipetteColor;

                isEyedropperMode = false;
                myInkCanvas.Cursor = Cursors.Arrow;
                return;
            }

            // Если активирован режим заливки
            if (isFillMode)
            {
                Point point = e.GetPosition(myInkCanvas);
                int x = (int)point.X;
                int y = (int)point.Y;

                RenderTargetBitmap rtb = new RenderTargetBitmap(
                    (int)myInkCanvas.ActualWidth,
                    (int)myInkCanvas.ActualHeight,
                    96, 96, PixelFormats.Pbgra32);
                rtb.Render(myInkCanvas);

                WriteableBitmap wb = new WriteableBitmap(rtb);
                Color targetColor = GetPixelColor(wb, x, y);
                Color fillColor = colorPicker.SelectedColor ?? Colors.Black;

                if (targetColor != fillColor)
                {
                    WriteableBitmap result = FloodFill(wb, x, y, targetColor, fillColor);
                    myInkCanvas.Background = new ImageBrush(result);
                }

                isFillMode = false;
                myInkCanvas.Cursor = Cursors.Arrow;
            }
        }
        private Color GetPixelColor(WriteableBitmap bmp, int x, int y)
        {
            byte[] pixels = new byte[4];
            bmp.CopyPixels(new Int32Rect(x, y, 1, 1), pixels, 4, 0);
            return Color.FromArgb(pixels[3], pixels[2], pixels[1], pixels[0]);
        }

        private WriteableBitmap FloodFill(WriteableBitmap bmp, int x, int y, Color targetColor, Color replacementColor)
        {
            int width = bmp.PixelWidth;
            int height = bmp.PixelHeight;
            int[] pixels = new int[width * height];
            bmp.CopyPixels(pixels, width * 4, 0);

            int target = ColorToInt(targetColor);
            int replacement = ColorToInt(replacementColor);

            if (target == replacement) return bmp;

            Queue<Point> q = new Queue<Point>();
            q.Enqueue(new Point(x, y));

            while (q.Count > 0)
            {
                Point p = q.Dequeue();
                int px = (int)p.X;
                int py = (int)p.Y;

                if (px < 0 || px >= width || py < 0 || py >= height)
                    continue;

                int index = py * width + px;
                if (pixels[index] != target)
                    continue;

                pixels[index] = replacement;

                q.Enqueue(new Point(px + 1, py));
                q.Enqueue(new Point(px - 1, py));
                q.Enqueue(new Point(px, py + 1));
                q.Enqueue(new Point(px, py - 1));
            }

            WriteableBitmap newBmp = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            newBmp.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            return newBmp;
        }

        private int ColorToInt(Color color)
        {
            return (color.A << 24) | (color.R << 16) | (color.G << 8) | color.B;
        }
    }
}
