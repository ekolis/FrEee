using System.Drawing;
using FrEee.UI.Blazor.Models;
using SkiaSharp;

namespace FrEee.UI.Blazor.Components
{
	public class ImageDisplayViewModel : ViewModelBase
	{
		public SKBitmap? Image { get; set; }

		public string? ImageSource
		{
			get
			{
				if (Image is null)
				{
					return null;
				}

				// TODO: cache image source until image changes
				var dataString = Convert.ToBase64String(Image.Bytes);
				using var skData = SKData.CreateCopy(Image.Bytes);
				using var codecFromBytes = SKCodec.Create(skData);
				var format = codecFromBytes?.EncodedFormat.ToString().ToLowerInvariant() ?? "unknown";
				return $"data:image/{format};base64,{dataString}";
			}
		}

		public Color BackgroundColor { get; set; }

		public double AspectRatio =>
			Image is null ? 1 : ((double)Image.Width / (double)Image.Height);

		public Action OnClick { get; set; } = () => { };
	}
}
