using System;
using System.Collections.Generic;
using System.Numerics;
using Pal.Client.Rendering;
using Pal.Common;
using static Pal.Client.Rendering.SplatoonRenderer;

namespace Pal.Client.Floors
{
    /// <summary>
    /// Base class for <see cref="MemoryLocation"/> and <see cref="EphemeralLocation"/>.
    /// </summary>
    internal abstract class MemoryLocation
    {
        public required EType Type { get; init; }
        public required Vector3 Position { get; init; }
        public bool Seen { get; set; }

        public SplatoonElement? RenderElement { get; set; }
        public SplatoonElement? RenderElement2 { get; set; }

        public enum EType
        {
            Unknown,

            Trap,
            Hoard,

            SilverCoffer,
            GoldCoffer,
        }

        public override bool Equals(object? obj)
        {
            return obj is MemoryLocation otherLocation &&
                   Type == otherLocation.Type &&
                   PalaceMath.IsNearlySamePosition(Position, otherLocation.Position);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Type, PalaceMath.GetHashCode(Position));
        }
    }
}
