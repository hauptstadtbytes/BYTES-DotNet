# Imaging

The BYTES.NET.Imaging namespace is used to convert images into a matrix, and work with the parsed image.

**Caveats**: For now, only 
- .jpg, 
- .png
- .tif/ .tiff 
is *explicitly* supported by our code. We use `System.Windows.Media.Imaging` as the basis for our parsers, which supports multiple image formats. Our code works with image types other than .jpg and .tif. But we do not guarantee it. Use it at your own discretion.

## Parse image
To parse an image, use the Parser class. It returns either an array of Grayscale or RGB images, as well as the metadata. 

To parse the image `grayscale.tif` saved in `"C:\Users\username\Downloads"`, we call Load():

```csharp
using BYTES.NET.Imaging.API;

Parser.Load("C:\\Users\\username\\Downloads\\grayscale.tif");
```

## Access value matrix
The result or parsing and image is either
- a single GraylevelImage for single-frame tif(f)s/ grayscale images
- multiple GraylevelImages for multi-frame tif(f)s
- three GraylevelImages and a RGBImage for color images.

The resulting images are saved in an array.

### Accessing parsed grayscale image
For single-frame grayscale images, we recieve this array:
`[GraylevelImage]`

So to access the pixel values, use:

```csharp
GraylevelImage gray = (GraylevelImage)Parser.Load(path)[0];
ushort[] values = gray.Values;
```

### Accessing parsed color images
Our RGBImage class saves each color space as its own GraylevelImage. To access the parsed value matrices, use:

```csharp
IImage[] result = Parser.Load(path);

GraylevelImage red = (GraylevelImage)result[0];
GraylevelImage green = (GraylevelImage)result[1];
GraylevelImage blue = (GraylevelImage)result[2];
RGBImage rgb = (RGBImage)result[3];

ushort[] rValues = red.Values;
ushort[] gValues = green.Values;
ushort[] bValues = blue.Values;
```