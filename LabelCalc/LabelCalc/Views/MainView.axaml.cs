using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;

namespace LabelCalc.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
        }

        private async void InputElement_OnTapped(object? sender, TappedEventArgs e)
        {
            if(sender is not Control control) return;
            
            double width = control.Width > 0 ? control.Width : control.Bounds.Width;
            double height = control.Height > 0 ? control.Height : control.Bounds.Height;
            
            if (width <= 0 || height <= 0) return;
            
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            IStorageProvider? sp = topLevel?.StorageProvider;
            IStorageFile? file = null;
            
            if (sp is not null)
            {
                file = await sp.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "Сохранить",
                    SuggestedFileName = $"Blueprint_{System.DateTime.Now:yyyyMMdd_HHmmss}",
                    DefaultExtension = ".png",
                    FileTypeChoices = [
                        new FilePickerFileType("Изображение")
                        {
                            MimeTypes = ["image/png"],
                            Patterns = ["*.png"]
                        }
                    ]
                });
            }
            
            if (file is null) return;
            
            double dpiScale = 4.0; 
            PixelSize pixelSize = new((int)(width * dpiScale), (int)(height * dpiScale));
            Vector dpi = new(96 * dpiScale, 96 * dpiScale);

            RenderTargetBitmap bitmap = new(pixelSize, dpi);
            
            try 
            {
                control.Measure(new Size(width, height));
                control.Arrange(new Rect(0, 0, width, height));

                bitmap.Render(control);

                control.InvalidateMeasure();
                control.InvalidateArrange();

                await using Stream stream = await file.OpenWriteAsync();
                bitmap.Save(stream);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}