using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Cuts a picture into jagged pieces (the cells round points scattered over it), each piece a sprite of its own
    /// that shows only its part of the picture. A picture with an outline drawn behind it (a child "Outline") is cut
    /// along the same lines, so each piece keeps its own bit of edge. Cuts are made once per picture and kept.
    /// </summary>
    public static class SpriteCuts
    {
        public readonly struct Piece
        {
            public readonly Sprite Body;
            /// <summary>Its bit of the outline, or null.</summary>
            public readonly Sprite Outline;
            /// <summary>Where it sits in the picture (the picture's own units, from its pivot).</summary>
            public readonly Vector2 Anchor;
            /// <summary>About how wide it is (the picture's own units).</summary>
            public readonly float Size;

            public Piece(Sprite body, Sprite outline, Vector2 anchor, float size)
            {
                Body = body;
                Outline = outline;
                Anchor = anchor;
                Size = size;
            }
        }

        static readonly Dictionary<(Sprite, Sprite), Piece[]> Cache = new();
        // Reused while cutting.
        static readonly List<Vector2> Sites = new();
        static readonly List<Vector2> Cell = new();
        static readonly List<Vector2> Clipped = new();
        static readonly List<Vector2> Scratch = new();

        /// <summary>Best-candidate sampling: tries for each point, the farthest from the others kept.</summary>
        const int Tries = 8;

        public static bool IsCut(Sprite body, Sprite outline) =>
            Cache.TryGetValue((body, outline), out Piece[] cached) && (cached.Length == 0 || cached[0].Body != null);

        /// <summary>The pieces of <paramref name="body"/> (made the first time, about <paramref name="count"/> of them).</summary>
        /// <remarks>
        /// Pieces unloaded since (a scene change can unload made sprites nothing in the scene uses) are cut again; the
        /// levels cut their bosses as they load, so that happens then, not mid-fight.
        /// </remarks>
        public static Piece[] Cut(Sprite body, Sprite outline, int count)
        {
            if (Cache.TryGetValue((body, outline), out Piece[] cached) && (cached.Length == 0 || cached[0].Body != null))
                return cached;
            Piece[] pieces = Make(body, outline, Mathf.Max(1, count));
            Cache[(body, outline)] = pieces;
            return pieces;
        }

        static Piece[] Make(Sprite body, Sprite outline, int count)
        {
            Rect bodyBox = LocalBox(body);
            Rect region = outline != null ? Union(bodyBox, LocalBox(outline)) : bodyBox;
            // Seeded by the picture, so it always breaks the same way.
            var random = new System.Random(body.name.GetHashCode() ^ count);
            Scatter(body, count, random);

            var pieces = new List<Piece>(Sites.Count);
            for (int i = 0; i < Sites.Count; i++)
            {
                Box(region, Cell);
                for (int j = 0; j < Sites.Count && Cell.Count >= 3; j++)
                    if (j != i) Nearer(Cell, Sites[i], Sites[j]);
                if (Cell.Count < 3) continue;
                Vector2 anchor = Centroid(Cell);

                Sprite bodyPiece = PieceOf(body, bodyBox, anchor);
                if (bodyPiece == null) continue;
                Sprite outlinePiece = outline != null ? PieceOf(outline, LocalBox(outline), anchor) : null;
                Rect bounds = Bounds(Cell);
                pieces.Add(new Piece(bodyPiece, outlinePiece, anchor, Mathf.Max(bounds.width, bounds.height)));
            }
            return pieces.ToArray();
        }

        /// <summary>Points spread over the opaque part of the picture (its tight mesh), not too close together.</summary>
        static void Scatter(Sprite sprite, int count, System.Random random)
        {
            Sites.Clear();
            Vector2[] vertices = sprite.vertices;
            ushort[] triangles = sprite.triangles;
            int triangleCount = triangles.Length / 3;
            var areas = new float[triangleCount];
            float total = 0f;
            for (int t = 0; t < triangleCount; t++)
            {
                Vector2 a = vertices[triangles[t * 3]], b = vertices[triangles[t * 3 + 1]], c = vertices[triangles[t * 3 + 2]];
                total += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y)) * 0.5f;
                areas[t] = total;
            }
            if (total <= 0f) return;

            for (int n = 0; n < count; n++)
            {
                Vector2 best = default;
                float bestDistance = -1f;
                for (int k = 0; k < Tries; k++)
                {
                    Vector2 candidate = PointIn(vertices, triangles, areas, total, random);
                    float nearest = float.MaxValue;
                    foreach (Vector2 site in Sites) nearest = Mathf.Min(nearest, (site - candidate).sqrMagnitude);
                    if (nearest > bestDistance)
                    {
                        bestDistance = nearest;
                        best = candidate;
                    }
                }
                Sites.Add(best);
            }
        }

        static Vector2 PointIn(Vector2[] vertices, ushort[] triangles, float[] areas, float total, System.Random random)
        {
            float pick = (float)random.NextDouble() * total;
            int t = 0;
            while (t < areas.Length - 1 && areas[t] < pick) t++;
            Vector2 a = vertices[triangles[t * 3]], b = vertices[triangles[t * 3 + 1]], c = vertices[triangles[t * 3 + 2]];
            float u = (float)random.NextDouble(), v = (float)random.NextDouble();
            if (u + v > 1f)
            {
                u = 1f - u;
                v = 1f - v;
            }
            return a + (b - a) * u + (c - a) * v;
        }

        /// <summary>Keeps the part of the polygon nearer to <paramref name="site"/> than to <paramref name="other"/>.</summary>
        static void Nearer(List<Vector2> polygon, Vector2 site, Vector2 other)
        {
            Vector2 normal = other - site;
            float limit = Vector2.Dot((site + other) * 0.5f, normal);
            ClipHalfPlane(polygon, normal, limit);
        }

        /// <summary>Keeps the points p with dot(p, normal) &lt;= limit (Sutherland-Hodgman, one edge).</summary>
        static void ClipHalfPlane(List<Vector2> polygon, Vector2 normal, float limit)
        {
            Scratch.Clear();
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i], b = polygon[(i + 1) % polygon.Count];
                float da = Vector2.Dot(a, normal) - limit, db = Vector2.Dot(b, normal) - limit;
                if (da <= 0f) Scratch.Add(a);
                if (da <= 0f != db <= 0f) Scratch.Add(a + (b - a) * (da / (da - db)));
            }
            polygon.Clear();
            polygon.AddRange(Scratch);
        }

        /// <summary>The cell's share of one picture, as a sprite with the cell's shape; null if it misses it.</summary>
        static Sprite PieceOf(Sprite source, Rect box, Vector2 anchor)
        {
            Clipped.Clear();
            Clipped.AddRange(Cell);
            ClipHalfPlane(Clipped, Vector2.left, -box.xMin);
            ClipHalfPlane(Clipped, Vector2.right, box.xMax);
            ClipHalfPlane(Clipped, Vector2.down, -box.yMin);
            ClipHalfPlane(Clipped, Vector2.up, box.yMax);
            if (Clipped.Count < 3) return null;

            // To the picture's pixels.
            float ppu = source.pixelsPerUnit;
            Vector2 pivot = source.pivot;
            Vector2 size = source.rect.size;
            Vector2 min = size, max = Vector2.zero;
            for (int i = 0; i < Clipped.Count; i++)
            {
                Vector2 p = Clipped[i] * ppu + pivot;
                Clipped[i] = p;
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            min = Vector2.Max(Vector2.zero, new Vector2(Mathf.Floor(min.x), Mathf.Floor(min.y)));
            max = Vector2.Min(size, new Vector2(Mathf.Ceil(max.x), Mathf.Ceil(max.y)));
            Vector2 extent = max - min;
            if (extent.x < 1f || extent.y < 1f) return null;

            var rect = new Rect(source.rect.position + min, extent);
            Vector2 pivotInPiece = anchor * ppu + pivot - min;
            Sprite piece = Sprite.Create(source.texture, rect, new Vector2(pivotInPiece.x / extent.x, pivotInPiece.y / extent.y),
                ppu, 0, SpriteMeshType.FullRect);
            piece.name = source.name + "_piece";

            var vertices = new Vector2[Clipped.Count];
            for (int i = 0; i < Clipped.Count; i++)
            {
                Vector2 p = Clipped[i] - min;
                vertices[i] = new Vector2(Mathf.Clamp(p.x, 0f, extent.x), Mathf.Clamp(p.y, 0f, extent.y));
            }
            var triangles = new ushort[(Clipped.Count - 2) * 3];
            for (int i = 0; i < Clipped.Count - 2; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = (ushort)(i + 1);
                triangles[i * 3 + 2] = (ushort)(i + 2);
            }
            // The clipping keeps the polygon's winding; a sprite wants clockwise triangles.
            if (SignedArea(vertices) > 0f)
                for (int i = 0; i < triangles.Length; i += 3) (triangles[i + 1], triangles[i + 2]) = (triangles[i + 2], triangles[i + 1]);
            piece.OverrideGeometry(vertices, triangles);
            return piece;
        }

        /// <summary>The picture's rectangle in its own units, from its pivot.</summary>
        static Rect LocalBox(Sprite sprite)
        {
            float ppu = sprite.pixelsPerUnit;
            return new Rect(-sprite.pivot / ppu, sprite.rect.size / ppu);
        }

        static Rect Union(Rect a, Rect b) =>
            Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax),
                Mathf.Max(a.yMax, b.yMax));

        static void Box(Rect r, List<Vector2> polygon)
        {
            polygon.Clear();
            polygon.Add(new Vector2(r.xMin, r.yMin));
            polygon.Add(new Vector2(r.xMax, r.yMin));
            polygon.Add(new Vector2(r.xMax, r.yMax));
            polygon.Add(new Vector2(r.xMin, r.yMax));
        }

        static Rect Bounds(List<Vector2> polygon)
        {
            Vector2 min = polygon[0], max = polygon[0];
            foreach (Vector2 p in polygon)
            {
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        static float SignedArea(IReadOnlyList<Vector2> polygon)
        {
            float area = 0f;
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i], b = polygon[(i + 1) % polygon.Count];
                area += a.x * b.y - b.x * a.y;
            }
            return area * 0.5f;
        }

        static Vector2 Centroid(List<Vector2> polygon)
        {
            float area = 0f;
            Vector2 sum = Vector2.zero;
            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i], b = polygon[(i + 1) % polygon.Count];
                float cross = a.x * b.y - b.x * a.y;
                area += cross;
                sum += (a + b) * cross;
            }
            if (Mathf.Abs(area) < 1e-6f) return polygon[0];
            return sum / (3f * area);
        }
    }
}
