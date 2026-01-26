using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Verlet
{
    public class VerletSegment
    {
        public Vector2 Position, oldPosition;
        public bool Locked;
        public VerletSegment(Vector2 position, bool locked = false)
        {
            Position = position;
            oldPosition = position;
            Locked = locked;
        }

        public static List<VerletSegment> VerletSimulation(List<VerletSegment> segments, int RopeDistance, int loops, Vector2? gravity = null)
        {
            gravity ??= Vector2.UnitY * 0.3f;

            // Referenced from https://www.youtube.com/watch?v=PGk0rnyTa1U&t=400s.
            foreach (VerletSegment segment in segments)
            {
                if (!segment.Locked)
                {
                    Vector2 positionBeforeUpdate = segment.Position;

                    segment.Position += (segment.Position - segment.oldPosition);
                    segment.Position += gravity.Value;

                    segment.oldPosition = positionBeforeUpdate;
                }
            }

            int segmentCount = segments.Count;

            for (int i = 0; i < loops; i++)
            {
                for (int j = 0; j < segmentCount - 1; j++)
                {
                    VerletSegment segmentStart = segments[j];
                    VerletSegment segmentEnd = segments[j + 1];

                    Vector2 ropeCenter = (segmentStart.Position + segmentEnd.Position) / 2f;
                    Vector2 ropeDirection = Utils.SafeNormalize(segmentStart.Position - segmentEnd.Position, Vector2.UnitY);

                    if (!segmentStart.Locked)
                        segmentStart.Position = ropeCenter + ropeDirection * RopeDistance / 2f;

                    if (!segmentEnd.Locked)
                        segmentEnd.Position = ropeCenter - ropeDirection * RopeDistance / 2f;

                    segments[j] = segmentStart;
                    segments[j + 1] = segmentEnd;
                }
            }

            return segments;
        }
    }
}
