using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace BYTES.NET.Imaging.API
{
    /// <summary>
    /// base image interface
    /// </summary>
    public interface IImage
    {
        /// <summary>
        /// name property
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// method returning a BitmapSource class instance
        /// </summary>
        /// <returns></returns>
        BitmapSource GetBitmapSource();
    }
}
