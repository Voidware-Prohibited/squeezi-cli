using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

public class ImagePackerService
{
    private readonly bool _isNormalMode;

    public ImagePackerService(bool isNormalMode)
    {
        _isNormalMode = isNormalMode;
    }

    public Image<Rgba32> Pack(string rFile, string gFile, string bFile, string aFile)
    {
        using var rImage = LoadGreyscalePng(rFile);
        using var gImage = LoadGreyscalePng(gFile);
        using var bImage = LoadGreyscalePng(bFile);
        using var aImage = LoadGreyscalePng(aFile);

        var width = rImage.Width;
        var height = rImage.Height;

        var outputImage = new Image<Rgba32>(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var rPixel = rImage[x, y].PackedValue;
                var gPixel = gImage[x, y].PackedValue;
                var bPixel = bImage?[x, y].PackedValue ?? 0;
                var aPixel = aImage?[x, y].PackedValue ?? 255;

                byte rValue, gValue;
                if (_isNormalMode)
                {
                    // Special handling for normal maps. R and G channels are packed with the normal map.
                    var normalPixel = rImage[x, y].ToScaledVector4();
                    rValue = (byte)((normalPixel.X + 1) / 2 * 255);
                    gValue = (byte)((normalPixel.Y + 1) / 2 * 255);
                }
                else
                {
                    rValue = (byte)rPixel;
                    gValue = (byte)gPixel;
                }

                outputImage[x, y] = new Rgba32(rValue, gValue, (byte)bPixel, (byte)aPixel);
            }
        }
        return outputImage;
    }

    private Image<L8> LoadGreyscalePng(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
        {
            return new Image<L8>(1, 1);
        }
        return Image.Load<L8>(filePath);
    }
}