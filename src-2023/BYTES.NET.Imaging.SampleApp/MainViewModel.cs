using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using BYTES.NET.Imaging.API;
using BYTES.NET.WPF.MVVM;

namespace BYTES.NET.Imaging.SampleApp
{
    /// <summary>
    /// main viewmodel of the sample app. inherits from BYTES.NET.WPF
    /// </summary>
    public class MainViewModel : ViewModel<MainWindow>
    {
        #region private properties

        private IImage _selectedImage;
        private BitmapSource _overlayImage;
        private BitmapSource _displayImage;

        private DataView _values;

        private string _sourceFormat;
        private int _threshold;
        
        #endregion


        #region public properties

        public ObservableCollection<IImage> Images { get; } = new();

        public IImage SelectedImage
        {
            get => _selectedImage;
            set
            {
                _selectedImage = value;
                OnPropertyChanged();
                Update();
            }
        }

        public BitmapSource DisplayImage
        {
            get => _displayImage;
            private set { _displayImage = value; OnPropertyChanged(); }
        }

        public BitmapSource OverlayImage
        {
            get => _overlayImage;
            private set { _overlayImage = value; OnPropertyChanged(); }
        }

        public DataView Values
        {
            get => _values;
            private set { _values = value; OnPropertyChanged(); }
        }

        public string SourceFormat
        {
            get => _sourceFormat;
            private set { _sourceFormat = value; OnPropertyChanged(); }
        }

        public int Threshold
        {
            get => _threshold;
            set { _threshold = value; OnPropertyChanged(); }
        }

        public bool IsGrayscale => SelectedImage is GraylevelImage;

        #endregion


        #region constructor

        public MainViewModel()
        {
            Commands["Load"] = new ViewModelRelayCommand(Load);
            Commands["Threshold"] = new ViewModelRelayCommand(ApplyThreshold);
        }

        #endregion


        #region private methods

        private void Load()
        {
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog
            {
                // for now we want to be able to print more than just jpg and tiff
                // since System.Windows.Media.Imaging can support those types
                Filter = "Images|*.png;*.bmp;*.tif;*.tiff;*.jpg;*.jpeg"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            using (FileStream stream = File.OpenRead(dialog.FileName))
            {
                BitmapDecoder decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                SourceFormat = string.Join(", ", decoder.Frames.Select(f => f.Format.ToString()).Distinct());
            }

            Images.Clear();

            foreach (IImage image in Parser.Load(dialog.FileName))
            {
                Images.Add(image);
            }
                
            SelectedImage = Images.FirstOrDefault();
        }

        private void ApplyThreshold()
        {
            if (SelectedImage is not GraylevelImage gray)
            {
                return;
            }

            if (ShowOverlay)
            {
                UpdateOverlay();
            }
            else
            {
                ShowOverlay = true;
            }
        }

        private void UpdateOverlay()
        {
            if (ShowOverlay && SelectedImage is GraylevelImage gray)
            {
                bool[,] mask = GraylevelImage.Thresholding(gray, Threshold);
                OverlayImage = CreateOverlay(mask, Colors.Red);
            }
            else
            {
                OverlayImage = null;
            }
        }

        private static BitmapSource CreateOverlay(bool[,] mask, Color color)
        {
            int w = mask.GetLength(0);
            int h = mask.GetLength(1);
            int stride = w * 4;
            byte[] pixels = new byte[h * stride];  

            for (int row = 0; row < h; row++)
            {
                for (int col = 0; col < w; col++)
                {
                    if (!mask[col, row])
                    {
                        continue;
                    }

                    int i = row * stride + col * 4;
                    pixels[i] = color.B;
                    pixels[i + 1] = color.G;
                    pixels[i + 2] = color.R;
                    pixels[i + 3] = 255;
                }
            }

            BitmapSource bmp = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
            bmp.Freeze();
            return bmp;
        }

        private void Update()
        {
            if (SelectedImage is GraylevelImage gray)
            {
                DisplayImage = ToBitmap(gray.Values);
                Values = ToTable(gray.Values);
            }
            else if (SelectedImage is RGBImage rgb)
            {
                DisplayImage = rgb.GetBitmapSource();
                Values = ToTable(DisplayImage);
            }
            else
            {
                DisplayImage = null;
                Values = null;
            }

            UpdateOverlay();
            OnPropertyChanged(nameof(IsGrayscale));
        }

        private static BitmapSource ToBitmap(int[,] v)
        {
            int w = v.GetLength(0), h = v.GetLength(1);
            int max = System.Math.Max(1, v.Cast<int>().Max());

            byte[] pixels = new byte[w * h];

            for (int row = 0; row < h; row++)
            {
                for (int col = 0; col < w; col++)
                {
                    pixels[row * w + col] = (byte)(v[col, row] * 255.0 / max);
                }
            }

            BitmapSource bitmap = BitmapSource.Create(w, h, 96, 96, PixelFormats.Gray8, null, pixels, w);
            bitmap.Freeze();
            return bitmap;
        }

        private static DataView ToTable(int[,] v)
        {
            const int limit = 100;
            int cols = System.Math.Min(v.GetLength(0), limit);
            int rows = System.Math.Min(v.GetLength(1), limit);

            DataTable table = new DataTable();

            for (int col = 0; col < cols; col++)
            {
                table.Columns.Add(col.ToString(), typeof(int));
            }

            for (int row = 0; row < rows; row++)
            {
                DataRow r = table.NewRow();

                for (int col = 0; col < cols; col++)
                {
                    r[col] = v[col, row];
                }

                table.Rows.Add(r);
            }

            return table.DefaultView;
        }

        private static DataView ToTable(BitmapSource bitmap)
        {
            BitmapSource rgb24 = new FormatConvertedBitmap(bitmap, PixelFormats.Rgb24, null, 0);

            int width = rgb24.PixelWidth;
            int height = rgb24.PixelHeight;
            int stride = width * 3;

            byte[] pixels = new byte[stride * height];
            rgb24.CopyPixels(pixels, stride, 0);

            DataTable table = new DataTable();

            for (int col = 0; col < width; col++)
            {
                table.Columns.Add(col.ToString(), typeof(string));
            }

            for (int row = 0; row < height; row++)
            {
                DataRow r = table.NewRow();

                for (int col = 0; col < width; col++)
                {
                    int i = row * stride + col * 3;
                    r[col] = $"({pixels[i]}, {pixels[i + 1]}, {pixels[i + 2]})";
                }

                table.Rows.Add(r);
            }

            return table.DefaultView;
        }
        #endregion

        private bool _showOverlay;
        public bool ShowOverlay
        {
            get => _showOverlay;
            set
            {
                if (_showOverlay == value) return;
                _showOverlay = value;
                OnPropertyChanged();
                UpdateOverlay();
            }
        }
    }
}
