using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;

namespace Viper.Desktop;

public sealed class ProductImage : Image
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };
    public static readonly StyledProperty<Uri?> UrlProperty =
        AvaloniaProperty.Register<ProductImage, Uri?>(nameof(Url));

    public Uri? Url
    {
        get => GetValue(UrlProperty);
        set => SetValue(UrlProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == UrlProperty)
            _ = LoadAsync(Url);
    }

    private async Task LoadAsync(Uri? url)
    {
        Source = null;
        if (url is null)
            return;

        try
        {
            using var stream = await Http.GetStreamAsync(url);
            if (Url == url)
                Source = Bitmap.DecodeToWidth(stream, 640);
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException
                                      or IOException or ArgumentException)
        {
            System.Diagnostics.Trace.WriteLine(error.Message);
        }
    }
}
