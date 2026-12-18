# Images
Our Imaging namespace supports two types of images: *grayscale* and *RGB*. Both inherit from the IImage interface.

# GraylevelImage
The basis for saving images as matrices. It implements the IImage interface and saves
- an image name
- the matrix representing the pixel values of the image
- the statistice for the value matrix

GraylevelImage uses the BYTES.NET.Math.MatrixData and MatrixStatistics classes to save the values of the image. 

# RGBImage
To save a colored image, we split each channel into its own GraylevelImage and save it as a private property of the RGBImage. 
It has the method `GetBitmapSource`, which returns the BitmapSource of the RGBImage and can be used to display it, as well as get the pixel values in tuples of three. 