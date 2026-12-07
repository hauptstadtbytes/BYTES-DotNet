# Imaging

The BYTES.NET.Imaging namespace is used to convert images into a matrix, and work with the parsed image.

**Caveats**: For now, only .jpg and .tif/ .tiff is *explicitly* supported by our code. We use `System.Windows.Media.Imaging` as the basis for our parsers, which supports multiple image formats. Our code works with image types other than .jpg and .tif. But we do not guarantee it. Use it at your own discretion.

## Parse image
To parse an image, use the Parser class. It returns either an array of Grayscale or RGB images, as well as the metadata. 

To parse an image, we call Load():



```
using BYTES.NET.Imaging.API;




```