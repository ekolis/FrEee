using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;

namespace FrEee.Objects.GameState;

/// <summary>
/// Something which has a picture.
/// </summary>
/// <remarks>
/// TODO: move actual image properties (e.g. Icon, Icon32, Portrait) to a view model to avoid cluttering the domain models
/// </remarks>
public interface IPictorial
{
    /// <summary>
    /// A small picture.
    /// </summary>
    SKBitmap Icon { get; }

    /// <summary>
    /// The icon pre-scaled to 32 pixels by 32 pixels.
    /// </summary>
    SKBitmap Icon32 { get; }

    /// <summary>
    /// Paths with fallbacks to the icon, relative to the Pictures folder.
    /// </summary>
    IEnumerable<string> IconPaths { get; }

    /// <summary>
    /// A large picture.
    /// </summary>
    SKBitmap Portrait { get; }

    /// <summary>
    /// Paths with fallbacks to the portrait, relative to the Pictures folder.
    /// </summary>
    IEnumerable<string> PortraitPaths { get; }
}