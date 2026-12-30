using FrEee.Objects.Civilization;
using FrEee.Objects.Space;
using FrEee.Objects.Technology;
using FrEee.Modding;
using FrEee.Modding.Templates;
using FrEee.Extensions;
using Svg;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using FrEee.Processes.Combat;
using FrEee.Processes.Setup;
using FrEee.Vehicles;
using FrEee.Vehicles.Types;
using SkiaSharp;

namespace FrEee.Utility;

/// <summary>
/// Utility methods for handling pictures.
/// </summary>
/// <remarks>
/// TODO: move this to FrEee.UI since it's completely irrelevant to the backend
/// </remarks>
public static class Pictures
{
	static Pictures()
	{
		// Set up the generic images
		SKBitmap img;
		Graphics g;

		// TODO - moddable generic pics

		// TODO: draw generic pics using SkiaSharp
		/*
		// star
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.FillEllipse(new SolidBrush(Color.Yellow), 10, 10, 108, 108);
		g.DrawEllipse(new Pen(Color.White, 3), 10, 10, 108, 108);
		genericPictures.Add(typeof(Star), img);

		// planet
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.FillEllipse(new SolidBrush(Color.Blue), 10, 10, 108, 108);
		g.DrawEllipse(new Pen(Color.White, 3), 10, 10, 108, 108);
		genericPictures.Add(typeof(Planet), img);

		// asteroid field
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.FillEllipse(new SolidBrush(Color.Gray), 10, 10, 25, 25);
		g.FillEllipse(new SolidBrush(Color.Gray), 45, 15, 25, 25);
		g.FillEllipse(new SolidBrush(Color.Gray), 75, 90, 25, 25);
		g.FillEllipse(new SolidBrush(Color.Gray), 30, 70, 25, 25);
		g.FillEllipse(new SolidBrush(Color.Gray), 15, 60, 25, 25);
		genericPictures.Add(typeof(AsteroidField), img);

		// storm
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.Clear(Color.Purple);
		genericPictures.Add(typeof(Storm), img);

		// warp point
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.DrawEllipse(new Pen(Color.Blue, 3), 10, 10, 108, 108);
		g.DrawEllipse(new Pen(Color.Blue, 3), 20, 20, 88, 88);
		g.DrawEllipse(new Pen(Color.Blue, 3), 30, 20, 68, 68);
		genericPictures.Add(typeof(WarpPoint), img);

		// facility
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.FillRectangle(new SolidBrush(Color.Silver), 10, 10, 108, 108);
		genericPictures.Add(typeof(FacilityTemplate), img);

		// component
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		g.FillEllipse(new SolidBrush(Color.Silver), 10, 10, 108, 108);
		genericPictures.Add(typeof(ComponentTemplate), img);

		// hull/design/vehicle
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		var top = new Point(64, 0);
		var bottomLeft = new Point(0, 128);
		var bottomRight = new Point(128, 128);
		var pts = new Point[] { top, bottomLeft, bottomRight };
		g.FillPolygon(Brushes.Gray, pts);
		genericPictures.Add(typeof(IHull), img);
		genericPictures.Add(typeof(IDesign), img);
		genericPictures.Add(typeof(IVehicle), img);
		genericPictures.Add(typeof(Seeker), img);

		// fleet
		img = new SKBitmap(128, 128);
		g = Graphics.FromImage(img);
		top = new Point(64, 0);
		bottomLeft = new Point(32, 64);
		bottomRight = new Point(96, 64);
		pts = new Point[] { top, bottomLeft, bottomRight };
		g.FillPolygon(Brushes.Gray, pts);
		top = new Point(32, 128);
		bottomLeft = new Point(0, 192);
		bottomRight = new Point(64, 192);
		pts = new Point[] { top, bottomLeft, bottomRight };
		g.FillPolygon(Brushes.Gray, pts);
		top = new Point(96, 128);
		bottomLeft = new Point(64, 192);
		bottomRight = new Point(128, 192);
		pts = new Point[] { top, bottomLeft, bottomRight };
		g.FillPolygon(Brushes.Gray, pts);
		genericPictures.Add(typeof(Fleet), img);
		*/

		// TODO - mount, race, empire, seeker generic pics
	}

	/// <summary>
	/// Picture cache for raw images on disk.
	/// </summary>
	private static readonly IDictionary<string, SKBitmap?> fileCache = new Dictionary<string, SKBitmap?>();

	/// <summary>
	/// Generic pictures to use for space objects with missing pictures.
	/// </summary>
	private static readonly Dictionary<Type, SKBitmap?> genericPictures = new Dictionary<Type, SKBitmap?>();

	/// <summary>
	/// Picture cache for objects.
	/// </summary>
	private static readonly IDictionary<object, SKBitmap?> objectPortraits = new Dictionary<object, SKBitmap?>();

	/// <summary>
	/// Crops an image to a specific size at a specific position.
	/// </summary>
	/// <param name="src">The source image.</param>
	/// <param name="upperLeft">The upper left corner of the crop rectangle.</param>
	/// <param name="size">The size of the crop rectangle.</param>
	/// <returns>The cropped image.</returns>
	public static SKBitmap Crop(this SKBitmap src, Point upperLeft, Size size)
	{
		// TODO: crop image using SkiaSharp
		return src;
		/*
		// http://stackoverflow.com/questions/734930/how-to-crop-an-image-using-c
		var rect = new Rectangle(upperLeft, size);
		var bmp = new SKBitmap(size.Width, size.Height);
		var g = Graphics.FromImage(bmp);
		g.DrawImage(src, new Rectangle(0, 0, size.Width, size.Height), rect, GraphicsUnit.Pixel);
		return bmp;
		*/
	}

	/// <summary>
	/// Crops an image to a size relative to the source image's size with (1,1) being the full size of the image.
	/// </summary>
	/// <param name="src"></param>
	/// <param name="upperLeft"></param>
	/// <param name="size"></param>
	/// <returns></returns>
	public static SKBitmap CropRelative(this SKBitmap src, PointF upperLeft, SizeF size)
	{
		// TODO: crop image using SkiaSharp
		return src;
		/*
		var ul = new Point((int)(upperLeft.X * src.Width), (int)(upperLeft.Y * src.Height));
		var sz = new Size((int)(size.Width * src.Width), (int)(size.Height * src.Height));
		return src.Crop(ul, sz);
		*/
	}

	/// <summary>
	/// Scales an image and frames it in blank space.
	/// The image should be square.
	/// </summary>
	/// <param name="src">The source image.</param>
	/// <param name="scale">The scale factor.</param>
	/// <returns></returns>
	public static SKBitmap Frame(this SKBitmap src, double scale)
	{
		// TODO: frame image using SkiaSharp
		return src;
		
		/*
		if (src is null)
			return null;
		if (scale == 1d)
			return src.Copy();
		var scaled = src.Resize((int)Math.Ceiling(Math.Max(src.Width, src.Height) * scale));
		var result = new SKBitmap(src.Width, src.Height);
		var g = Graphics.FromImage(result);
		g.DrawImage(scaled, (result.Width - scaled.Width) / 2, (result.Height - scaled.Height) / 2);
		return result;
		*/
	}

	public static SKBitmap GetCachedImage(IEnumerable<string> paths, double scale = 1d)
	{
		foreach (var path in paths)
		{
			var img = GetCachedImage(path, scale);
			if (img != null)
				return img;
		}
		return null;
	}

	public static SKBitmap? GetCachedImage(string path, double scale = 1d)
	{
		if (string.IsNullOrEmpty(Path.GetExtension(path)))
		{
			// check SVG, then PNG, then BMP, if no extension specified
			// don't scale BMP files (unless they're specifically requested as BMP with a scale factor)
			// disable SVG until we can figure out how to load them into SkiaSharp
			return /*GetCachedImage(path + ".svg", scale)
			       ??*/ GetCachedImage(path + ".png", scale)
			       ?? GetCachedImage(path + ".bmp");
		}

		if (!fileCache.ContainsKey(path))
		{
			// make sure relative paths are relative to the executable, not some random working directory we might have started in (e.g. AutoPBW)
			if (path != Path.GetFullPath(path))
				path = Path.Combine(Path.GetFullPath(Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)), path);

			if (File.Exists(path))
			{
				try
				{
					if (path.ToLower().EndsWith(".svg"))
					{
						// TODO: draw SVG using SkiaSharp
						/*
						var svg = SvgDocument.Open(path);
						fileCache[path] = new SKBitmap(1, 1);
						fileCache[path] = svg.Draw(512, 512);
						*/
					}
					else
					{
						var bmp = SKBitmap.Decode(path);
						if (Path.GetExtension(path).ToLowerInvariant() == ".bmp")
						{
							// TODO: make bitmap transparent using SkiaSharp
							//bmp.MakeTransparent(Color.Black);
						}
						fileCache[path] = bmp;
					}
				}
				catch (Exception ex)
				{
					Console.Error.WriteLine("Could not load " + Path.GetFullPath(path) + ": " + ex.Message);
					fileCache[path] = null;
				}
			}
			else
			{
				Console.Error.WriteLine("Could not find " + Path.GetFullPath(path) + ".");
				fileCache[path] = null;
			}
		}
		return fileCache[path].Frame(scale);
	}

	public static SKBitmap GetGenericImage<T>(double scale = 1.0)
	{
		return GetGenericImage(typeof(T), scale);
	}

	public static SKBitmap GetGenericImage(VehicleTypes vt, double scale = 1.0)
	{
		// TODO: generic images per vehicle type
		return GetGenericImage<IVehicle>(scale);
	}

	/// <summary>
	/// Gets a generic SKBitmap for a type of object.
	/// </summary>
	/// <param name="type">The type of object.</param>
	/// <param name="scale">The scale factor. If less than 1, The image will be shrunk and "framed" with blank space.</param>
	/// <returns></returns>
	public static SKBitmap GetGenericImage(Type type, double scale = 1d)
	{
		if (genericPictures.ContainsKey(type))
			return genericPictures[type].Frame(scale);
		else
		{
			// check base type and interfaces
			if (type.BaseType != null && genericPictures.ContainsKey(type.BaseType))
				return genericPictures[type.BaseType].Frame(scale);

			foreach (var i in type.GetInterfaces())
			{
				if (genericPictures.ContainsKey(i))
					return genericPictures[i].Frame(scale);
			}

			// yay recursion
			SKBitmap img = null;
			if (type.BaseType != null)
				img = GetGenericImage(type.BaseType, scale);
			if (img != null)
				return img;
			foreach (var i in type.GetInterfaces())
			{
				img = GetGenericImage(i, scale);
				if (img != null)
					return img;
			}
		}
		return GetSolidColorImage(Color.Transparent);
	}

	/// <summary>
	/// Gets the icon SKBitmap for a stellar object.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(StellarObject sobj)
	{
		var portrait = GetPortrait(sobj);
		if (portrait == null)
			return null;
		var img = portrait.Resize(32);

		if (sobj is Planet)
		{
			var p = (Planet)sobj;
			if (p.Colony == null)
				p.DrawStatusIcons(img);
			else
				p.DrawPopulationBars(img);
		}

		return img;
	}

	/// <summary>
	/// Gets the icon image for a facility.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(FacilityTemplate f)
	{
		var portrait = GetPortrait(f);
		if (portrait == null)
			return null;
		var thumb = portrait.Resize(32);
		// TODO: draw Roman numeral using SkiaSharp
		/*
		var g = Graphics.FromImage(thumb);
		var font = new Font(FontFamily.GenericSansSerif, 9, FontStyle.Regular);
		var brush = Brushes.White;
		var sf = new StringFormat();
		sf.Alignment = StringAlignment.Far;
		sf.LineAlignment = StringAlignment.Far;
		if (f.RomanNumeral != null && f.RomanNumeral != 0)
			g.DrawString(f.RomanNumeral.Value.ToRomanNumeral(), font, brush, new Point(32, 32), sf);
		*/
		return thumb;
	}

	/// <summary>
	/// Gets the icon SKBitmap for a component.
	/// </summary>
	public static SKBitmap GetIcon(ComponentTemplate c)
	{
		var portrait = GetPortrait(c);
		if (portrait == null)
			return null;
		var thumb = portrait.Resize(32);
		// TODO: draw Roman numeral using SkiaSharp
		/*
		var g = Graphics.FromImage(thumb);
		var font = new Font(FontFamily.GenericSansSerif, 9, FontStyle.Regular);
		var brush = Brushes.White;
		var sf = new StringFormat();
		sf.Alignment = StringAlignment.Far;
		sf.LineAlignment = StringAlignment.Far;
		if (c.RomanNumeral != 0)
			g.DrawString(c.RomanNumeral.Value.ToRomanNumeral(), font, brush, new Point(32, 32), sf);
		*/
		return thumb;
	}

	/// <summary>
	/// Gets the icon SKBitmap for a mount.
	/// </summary>
	public static SKBitmap GetIcon(Mount m)
	{
		var portrait = GetPortrait(m);
		return portrait?.Resize(32);
	}

	public static SKBitmap GetIcon(IHull hull, string shipsetPath)
	{
		// allow for practically infinite variation in hull sizes within a confined range of SKBitmap sizes using a log function
		var maxSize = (double)Mod.Current.Hulls.Max(h => h.Size);
		var ratio = maxSize / hull.Size;
		var scale = 1d / (1d + Math.Log10(ratio));

		if (shipsetPath == null)
			return GetGenericImage(hull.GetType()).Frame(scale);
		if (!hull.PictureNames.Any())
			return GetGenericImage(hull.GetType()).Frame(scale);
		var paths = new List<string>();
		foreach (var s in hull.PictureNames)
		{
			if (Mod.Current.RootPath != null)
			{
				paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, "Mini_" + s));
				paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, shipsetPath + "_Mini_" + s)); // for SE4 shipset compatibility
				paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, s));
			}
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, "Mini_" + s));
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, shipsetPath + "_Mini_" + s)); // for SE4 shipset compatibility
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, s));
		}
		return (GetCachedImage(paths) ?? GetGenericImage(hull.GetType(), scale));
	}

	/// <summary>
	/// Gets the icon SKBitmap for a fleet.
	/// </summary>
	/// <param name="fleet"></param>
	/// <param name="shipsetPath"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(Fleet fleet, string shipsetPath, int size = 32)
	{
		if (shipsetPath == null)
			return GetGenericImage(fleet.GetType());
		var paths = new List<string>();

		string imageName = "Fleet";
		if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Fighter))
			imageName = "FighterGroup";
		else if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Satellite))
			imageName = "SatelliteGroup";
		else if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Drone))
			imageName = "DroneGroup";
		else if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Mine))
			imageName = "MineGroup";

		if (Mod.Current.RootPath != null)
		{
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, "Mini_" + imageName));
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, shipsetPath + "_Mini_" + imageName)); // for SE4 shipset compatibility
		}
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, "Mini_" + imageName));
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, shipsetPath + "_Mini_" + imageName)); // for SE4 shipset compatibility

		return (GetCachedImage(paths) ?? GetGenericImage(fleet.GetType())).Resize(size);
	}

	/// <summary>
	/// Gets the icon SKBitmap for a resource.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(Resource res)
	{
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "UI", "Resources", res.PictureName)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "UI", "Resources", res.PictureName)) ??
				GetSolidColorImage(res.Color, 20);
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "UI", "Resources", res.PictureName)) ??
				GetSolidColorImage(res.Color, 20);
		}
	}

	/// <summary>
	/// Gets the population icon SKBitmap for a race.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(this Race race)
	{
		if (race is null)
			return null;
		if (race.PopulationIconName == null)
			return GetGenericImage(typeof(Race));

		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", race.PopulationIconName, "Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", race.PopulationIconName, race.PopulationIconName + "_Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, "Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, race.PopulationIconName + "_Pop_Portrait")) ??
				// fall back on portrait if icon not found
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", race.PopulationIconName, "Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", race.PopulationIconName, race.PopulationIconName + "_Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, "Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, race.PopulationIconName + "_Race_Portrait")) ??
				GetGenericImage(race.GetType());
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, "Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, race.PopulationIconName + "_Pop_Portrait")) ??
				// fall back on portrait if icon not found
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, "Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", race.PopulationIconName, race.PopulationIconName + "_Race_Portrait")) ??
				GetGenericImage(race.GetType());
		}
	}

	/// <summary>
	/// Gets the insignia icon for an empire.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(Empire emp)
	{
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.InsigniaName, "Insignia")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.InsigniaName, emp.InsigniaName + "_Insignia")) ??
				Crop(GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.InsigniaName, emp.InsigniaName + "_Main")), new Rectangle(0, 0, 26, 18)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.InsigniaName, "Insignia")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.InsigniaName, emp.InsigniaName + "_Insignia")) ??
				Crop(GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.InsigniaName, emp.InsigniaName + "_Main")), new Rectangle(0, 0, 26, 18)) ??
				GetSolidColorImage(emp.Color);
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.InsigniaName, "Insignia")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.InsigniaName, emp.InsigniaName + "_Insignia")) ??
				Crop(GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.InsigniaName, emp.InsigniaName + "_Main")), new Rectangle(0, 0, 26, 18)) ??
				GetSolidColorImage(emp.Color);
		}
	}

	/// <summary>
	/// Gets the insignia icon for an empire template.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetIcon(EmpireTemplate emp)
	{
		var insigniaName = emp.InsigniaName;
		if (insigniaName == null)
			GetSolidColorImage(emp.Color);
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", insigniaName, "Insignia")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", insigniaName, insigniaName + "_Insignia")) ??
				Crop(GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", insigniaName, insigniaName + "_Main")), new Rectangle(0, 0, 26, 18)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", insigniaName, "Insignia")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", insigniaName, insigniaName + "_Insignia")) ??
				Crop(GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", insigniaName, insigniaName + "_Main")), new Rectangle(0, 0, 26, 18)) ??
				GetSolidColorImage(emp.Color);
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", insigniaName, "Insignia")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", insigniaName, insigniaName + "_Insignia")) ??
				Crop(GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", insigniaName, insigniaName + "_Main")), new Rectangle(0, 0, 26, 18)) ??
				GetSolidColorImage(emp.Color);
		}
	}

	public static SKBitmap? GetModImage(string path)
	{
		if (Mod.Current.RootPath == null)
			return GetCachedImage(path);
		return GetCachedImage(new string[]
		{
			Path.Combine("Mods", Mod.Current.RootPath, path),
			path
		});
	}

	public static SKBitmap GetModImage(params string[] paths)
	{
		if (Mod.Current.RootPath == null)
			return GetCachedImage(paths);
		var allpaths = new List<string>();
		foreach (var p in paths)
		{
			allpaths.Add(Path.Combine("Mods", Mod.Current.RootPath, p));
			allpaths.Add(p);
		}
		return GetCachedImage(allpaths);
	}

	/// <summary>
	/// Gets the portrait SKBitmap for a stellar object.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetPortrait(StellarObject sobj)
	{
		if (!objectPortraits.ContainsKey(sobj))
		{
			SKBitmap portrait;
			double scale = 1d;
			if (sobj.StellarSize == StellarSize.Huge)
				scale = 1d;
			else if (sobj.StellarSize == StellarSize.Large)
				scale = 0.875d;
			else if (sobj.StellarSize == StellarSize.Medium)
				scale = 0.75d;
			else if (sobj.StellarSize == StellarSize.Small)
				scale = 0.625d;
			else if (sobj.StellarSize == StellarSize.Tiny)
				scale = 0.5d;

			if (sobj.PictureName == null)
				return GetGenericImage(sobj.GetType(), scale);

			if (Mod.Current.RootPath != null)
			{
				portrait =
					GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Planets", sobj.PictureName), scale) ??
					GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Planets", sobj.PictureName), scale) ??
					GetFallbackImage(sobj, scale) ??
					GetGenericImage(sobj.GetType(), scale);
			}
			else
			{
				// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
				portrait =
					GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Planets", sobj.PictureName), scale) ??
					GetFallbackImage(sobj, scale) ??
					GetGenericImage(sobj.GetType(), scale);
			}

			// clone the image so we don't mess up the original cached version
			portrait = portrait.Copy();

			objectPortraits.Add(sobj, portrait);
		}

		return objectPortraits[sobj];
	}

	public static SKBitmap GetFallbackImage(StellarObject sobj, double scale = 1.0)
	{
		var path = Path.Combine("Pictures", "Planets");
		if (sobj is Planet p)
		{
			// deal with spaces in Gas Giant and Carbon Dioxide
			var surface = p.Surface;
			if (surface.Contains(" "))
				surface = surface.Substring(0, surface.IndexOf(' '));
			return (GetModImage(Path.Combine(path, $"Planet_{surface}_{p.Atmosphere.Replace(" ", "")}")) ?? GetModImage(Path.Combine(path, "Planet"))).Frame(scale);
		}
		else if (sobj is Star star)
		{
			return (GetModImage(Path.Combine(path, $"Star_{star.Color}")) ?? GetModImage(Path.Combine(path, "Star"))).Frame(scale);
		}
		else if (sobj is WarpPoint wp)
		{
			return GetModImage(Path.Combine(path, "WarpPoint")).Frame(scale);
		}
		else if (sobj is Storm storm)
		{
			return GetModImage(Path.Combine(path, "Storm")).Frame(scale);
		}
		else if (sobj is AsteroidField af)
		{
			return GetModImage(Path.Combine(path, "AsteroidField")).Frame(scale);
		}
		return null;
	}

	/// <summary>
	/// Gets the portrait SKBitmap for a facility.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetPortrait(FacilityTemplate f)
	{
		if (f.PictureName == null)
			return GetGenericImage(f.GetType());
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Facilities", f.PictureName)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Facilities", f.PictureName)) ??
				GetGenericImage(f.GetType());
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Facilities", f.PictureName)) ??
				GetGenericImage(f.GetType());
		}
	}

	/// <summary>
	/// Gets the portrait SKBitmap for a component.
	/// </summary>
	public static SKBitmap GetPortrait(ComponentTemplate c)
	{
		if (c.PictureName == null)
			return GetGenericImage(c.GetType());
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Components", c.PictureName)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Components", c.PictureName)) ??
				GetGenericImage(c.GetType());
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Components", c.PictureName)) ??
				GetGenericImage(c.GetType());
		}
	}

	/// <summary>
	/// Gets the portrait SKBitmap for a mount.
	/// </summary>
	public static SKBitmap GetPortrait(Mount m)
	{
		if (m.PictureName == null)
			return GetGenericImage(m.GetType());
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Mounts", m.PictureName)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Mounts", m.PictureName)) ??
				GetGenericImage(m.GetType());
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Mounts", m.PictureName)) ??
				GetGenericImage(m.GetType());
		}
	}

	public static SKBitmap GetPortrait(IHull hull, string shipsetPath)
	{
		if (shipsetPath == null)
			return GetGenericImage(hull.GetType());
		if (!hull.PictureNames.Any())
			return GetGenericImage(hull.GetType());
		var paths = new List<string>();

		// allow for practically infinite variation in hull sizes within a confined range of SKBitmap sizes using a log function
		var maxSize = (double)Mod.Current.Hulls.Max(h => h.Size);
		var ratio = maxSize / hull.Size;
		var scale = 1d / (1d + Math.Log10(ratio));

		foreach (var s in hull.PictureNames)
		{
			if (Mod.Current.RootPath != null)
			{
				paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, "Portrait_" + s));
				paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, shipsetPath + "_Portrait_" + s)); // for SE4 shipset compatibility
				paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, s));
			}
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, "Portrait_" + s));
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, shipsetPath + "_Portrait_" + s)); // for SE4 shipset compatibility
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, s));
		}
		return GetCachedImage(paths) ?? GetGenericImage(hull.GetType(), scale);
	}

	/// <summary>
	/// Gets the portrait SKBitmap for a fleet.
	/// </summary>
	/// <param name="fleet"></param>
	/// <param name="shipsetPath"></param>
	/// <returns></returns>
	public static SKBitmap GetPortrait(Fleet fleet, string shipsetPath)
	{
		if (shipsetPath == null)
			return GetGenericImage(fleet.GetType());
		var paths = new List<string>();

		string imageName = "Fleet";
		if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Fighter))
			imageName = "FighterGroup";
		else if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Satellite))
			imageName = "SatelliteGroup";
		else if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Drone))
			imageName = "DroneGroup";
		else if (fleet.LeafVehicles.All(v => v.VehicleType == VehicleTypes.Mine))
			imageName = "MineGroup";

		if (Mod.Current.RootPath != null)
		{
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, "Portrait_" + imageName));
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, shipsetPath + "_Portrait_" + imageName)); // for SE4 shipset compatibility
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, imageName));
		}
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, "Portrait_" + imageName));
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, shipsetPath + "_Portrait_" + imageName)); // for SE4 shipset compatibility
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, imageName));

		return GetCachedImage(paths) ?? GetGenericImage(fleet.GetType());
	}

	/// <summary>
	/// Gets the population portrait SKBitmap for a race.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetPortrait(Race race)
	{
		return GetIcon(race);
	}

	/// <summary>
	/// Gets the leader portrait for an empire.
	/// </summary>
	/// <param name="sobj"></param>
	/// <returns></returns>
	public static SKBitmap GetPortrait(Empire emp)
	{
		if (Mod.Current.RootPath != null)
		{
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.LeaderPortraitName, "Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.LeaderPortraitName, emp.LeaderPortraitName + "_Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, "Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, emp.LeaderPortraitName + "_Race_Portrait")) ??
				// fall back on icon if portrait not found
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.LeaderPortraitName, "Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", emp.LeaderPortraitName, emp.LeaderPortraitName + "_Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, "Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, emp.LeaderPortraitName + "_Pop_Portrait")) ??
				GetGenericImage(emp.GetType());
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, "Race_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, emp.LeaderPortraitName + "_Race_Portrait")) ??
				// fall back on icon if portrait not found
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, "Pop_Portrait")) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", emp.LeaderPortraitName, emp.LeaderPortraitName + "_Pop_Portrait")) ??
				GetGenericImage(emp.GetType());
		}
	}

	public static SKBitmap GetSolidColorImage(Color color, int size = 32)
	{
		var img = new SKBitmap(size, size);
		// TODO: draw solid color image using SkiaSharp
		/*
		var g = Graphics.FromImage(img);
		g.Clear(color);
		*/
		return img;
	}

	/// <summary>
	/// Gets a generic vehicle type SKBitmap for a shipset.
	/// </summary>
	/// <param name="shipsetPath"></param>
	/// <returns></returns>
	public static SKBitmap GetVehicleTypeImage(string shipsetPath, VehicleTypes vt = VehicleTypes.Fighter)
	{
		if (shipsetPath == null)
			return GetGenericImage(typeof(IUnit));
		var paths = new List<string>();

		string hullname;
		Type hulltype;
		switch (vt)
		{
			case VehicleTypes.Base:
				hullname = "BattleStation";
				break;

			case VehicleTypes.Drone:
				hullname = "Drone";
				break;

			case VehicleTypes.Fighter:
				hullname = "FighterMedium";
				break;

			case VehicleTypes.Mine:
				hullname = "Mine";
				break;

			case VehicleTypes.Satellite:
				hullname = "Satellite";
				break;

			case VehicleTypes.Ship:
				hullname = "Cruiser";
				break;

			case VehicleTypes.Troop:
				hullname = "TroopMedium";
				break;

			case VehicleTypes.WeaponPlatform:
				hullname = "WeapPlatformMedium";
				break;

			default:
				hullname = "Fighter";
				break;
		}

		if (Mod.Current.RootPath != null)
		{
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, "Portrait_" + hullname));
			paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", shipsetPath, shipsetPath + "_Portrait_" + hullname)); // for SE4 shipset compatibility
		}
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, "Portrait_" + hullname));
		paths.Add(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", shipsetPath, shipsetPath + "_Portrait_" + hullname)); // for SE4 shipset compatibility

		return GetCachedImage(paths) ?? GetGenericImage(vt);
	}

	/// <summary>
	/// Lists available empire insignia.
	/// </summary>
	/// <returns></returns>
	public static IEnumerable<string> ListInsignia()
	{
		var list = new List<string>();
		if (Mod.Current.RootPath != null)
		{
			if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races")))
				return list;
			foreach (var d in Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races")))
			{
				var name = Path.GetFileNameWithoutExtension(d);
				if (File.Exists(Path.Combine(d, "Insignia.png")) ||
					File.Exists(Path.Combine(d, "Insignia.bmp")) ||
					File.Exists(Path.Combine(d, name + "_Insignia.png")) ||
					File.Exists(Path.Combine(d, name + "_Insignia.bmp")) ||
					File.Exists(Path.Combine(d, name + "_Main.bmp")))
					list.Add(name);
			}
		}
		if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races")))
			return list.Distinct();
		foreach (var d in Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races")))
		{
			var name = Path.GetFileNameWithoutExtension(d);
			if (File.Exists(Path.Combine(d, "Insignia.png")) ||
				File.Exists(Path.Combine(d, "Insignia.bmp")) ||
				File.Exists(Path.Combine(d, name + "_Insignia.png")) ||
				File.Exists(Path.Combine(d, name + "_Main.bmp")))
				list.Add(name);
		}
		return list.OrderBy(q => q).Distinct();
	}

	/// <summary>
	/// Lists available leader portraits.
	/// </summary>
	/// <returns></returns>
	public static IEnumerable<string> ListLeaderPortraits()
	{
		var list = new List<string>();
		if (Mod.Current.RootPath != null)
		{
			if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races")))
				return list;
			foreach (var d in Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races")))
			{
				var name = Path.GetFileNameWithoutExtension(d);
				if (File.Exists(Path.Combine(d, "Race_Portrait.png")) ||
					File.Exists(Path.Combine(d, "Race_Portrait.bmp")) ||
					File.Exists(Path.Combine(d, "Pop_Portrait.png")) ||
					File.Exists(Path.Combine(d, "Pop_Portrait.bmp")) ||
					File.Exists(Path.Combine(d, name + "_Race_Portrait.png")) ||
					File.Exists(Path.Combine(d, name + "_Race_Portrait.bmp")) ||
					File.Exists(Path.Combine(d, name + "_Pop_Portrait.png")) ||
					File.Exists(Path.Combine(d, name + "_Pop_Portrait.bmp")))
					list.Add(name);
			}
		}
		if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races")))
			return list.Distinct();
		foreach (var d in Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races")))
		{
			var name = Path.GetFileNameWithoutExtension(d);
			if (File.Exists(Path.Combine(d, "Race_Portrait.png")) ||
				File.Exists(Path.Combine(d, "Race_Portrait.bmp")) ||
				File.Exists(Path.Combine(d, "Pop_Portrait.png")) ||
				File.Exists(Path.Combine(d, "Pop_Portrait.bmp")) ||
				File.Exists(Path.Combine(d, name + "_Race_Portrait.png")) ||
				File.Exists(Path.Combine(d, name + "_Race_Portrait.bmp")) ||
				File.Exists(Path.Combine(d, name + "_Pop_Portrait.png")) ||
				File.Exists(Path.Combine(d, name + "_Pop_Portrait.bmp")))
				list.Add(name);
		}
		return list.OrderBy(q => q).Distinct();
	}

	/// <summary>
	/// Lists available population icons.
	/// </summary>
	/// <returns></returns>
	public static IEnumerable<string> ListPopulationIcons()
	{
		// they use the same sources
		return ListLeaderPortraits();
	}

	/// <summary>
	/// Lists available shipsets.
	/// </summary>
	/// <returns></returns>
	public static IEnumerable<string> ListShipsets()
	{
		var list = new List<string>();
		if (Mod.Current.RootPath != null)
		{
			if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races")))
				return list;
			foreach (var d in Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races")))
				list.Add(Path.GetFileNameWithoutExtension(d));
		}
		if (!Directory.Exists(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races")))
			return list.Distinct();
		foreach (var d in Directory.GetDirectories(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races")))
			list.Add(Path.GetFileNameWithoutExtension(d));
		return list.OrderBy(q => q).Distinct();
	}

	/// <summary>
	/// Crops the specified image.
	/// </summary>
	/// <param name="img">The image.</param>
	/// <param name="cropArea">The crop area.</param>
	/// <returns>The cropped image.</returns>
	private static SKBitmap Crop(SKBitmap img, Rectangle cropArea)
	{
		// TODO: crop image using SkiaSharp
		return img;
		/*
		 if (img == null)
		    return null;
		Bitmap bmpImage = new SKBitmap(img);
		Bitmap bmpCrop = bmpImage.Clone(cropArea, bmpImage.PixelFormat);
		return (bmpCrop);
		*/
	}

	/*public static SKBitmap GetIcon(Seeker seeker)
	{
		if (Mod.Current.RootPath != null)
		{
			var fx = (SeekerWeaponDisplayEffect)seeker.WeaponInfo.DisplayEffect;
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Mods", Mod.Current.RootPath, "Pictures", "Races", seeker.Owner.ShipsetPath, fx.Name)) ??
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", seeker.Owner.ShipsetPath)) ??
				GetGenericImage(seeker.GetType());
		}
		else
		{
			// stock mod has no entry in Mods folder, and looking for a null path crashes Path.Combine
			var fx = (SeekerWeaponDisplayEffect)seeker.WeaponInfo.DisplayEffect;
			return
				GetCachedImage(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "Pictures", "Races", seeker.Owner.ShipsetPath, fx.Name)) ??
				GetGenericImage(seeker.GetType());
		}
	}*/
}