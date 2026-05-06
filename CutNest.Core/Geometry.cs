using netDxf;
using netDxf.Entities;
using DeepNestLib.Placement;
using static CutNest.Core.Parsing;

namespace CutNest.Core
{
    public static class Geometry
    {
        public readonly struct RectanF
        {
            public readonly float X;
            public readonly float Y;
            public readonly float Width;
            public readonly float Height;
            public RectanF(float x, float y, float width, float height)
            {
                X = x;
                Y = y;
                Width = width;
                Height = height;
            }
            public float Right => X + Width;
            public float Bottom => Y + Height;
        }

        public readonly struct SizeF
        {
                        public readonly float Width;
            public readonly float Height;
            public SizeF(float width, float height)
            {
                Width = width;
                Height = height;
            }
        }

        public static ParseResult IdentifyEntityType(EntityObject entity)
        { // Check type entity and returns the vertices or if unsupported null & entity type & reason
            var result = new ParseResult { EntityType = entity.Type.ToString() }; // Leave SkipReason null unless we actually skip.

            // Iterate through all entities in the DXF depending on type
            switch (entity)
            {
                case Polyline2D polyline2D when polyline2D.IsClosed: // closed polyline -> usable polygon.
                    result.Vertices = polyline2D.Vertexes
                        .Select(v => new Vector2((float)v.Position.X, (float)v.Position.Y))
                        .ToList();
                    break;

                case Polyline2D polyline2D when !polyline2D.IsClosed: // open polyline -> skip for now, may need grouping logic to combine into closed shapes.
                    result.Vertices = polyline2D.Vertexes
                        .Select(v => new Vector2((float)v.Position.X, (float)v.Position.Y))
                        .ToList();
                    result.SkipReason = $"Open Polyline2D (may need grouping so vertices.Count >= 3 true)";
                    break;

                case Circle circle:
                    const int segments = 64;
                    result.Vertices = new List<Vector2>(segments + 1); // +1 to close loop, helps performance a bit by reducing internal resizing/copying. List<Vector2>(capacity) sets capacity, not count.
                    for (int i = 0; i < segments; i++)
                    {
                        double angle = 2 * Math.PI * i / segments;
                        float x = (float)(circle.Center.X + circle.Radius * Math.Cos(angle));
                        float y = (float)(circle.Center.Y + circle.Radius * Math.Sin(angle));
                        result.Vertices.Add(new Vector2(x, y));
                    }
                    if (result.Vertices.Count > 0 && !result.Vertices.First().Equals(result.Vertices.Last()))
                        result.Vertices.Add(result.Vertices.First()); // ensure closed loop so downstream code can treat it as a polygon
                    
                    break;

                case Line line:
                    // Just return the start and end points, future handle grouping here
                    result.Vertices =  new List<Vector2>(2) // pre-alloc means fewer reallocations.
                    {
                        new Vector2((float)line.StartPoint.X, (float)line.StartPoint.Y),
                        new Vector2((float)line.EndPoint.X, (float)line.EndPoint.Y)
                    };
                    result.SkipReason = $"Open Line (may need grouping so >= 3 true)";
                    break;               

                default:
                    result.Vertices = null;
                    result.SkipReason = $"Unsupported entity type";
                    break;
            }
            return result;
        }

        public static RectanF GetBounds(List<Vector2> vertices)
        {   // calculate bounding box
            if (vertices == null || vertices.Count == 0)
                throw new ArgumentException("Cannot calculate bounds for an empty vertex list.");
            float minX = (float)vertices.Min(v => v.X), maxX = (float)vertices.Max(v => v.X);
            float minY = (float)vertices.Min(v => v.Y), maxY = (float)vertices.Max(v => v.Y);
            // return a bounding box             Width        Height 
            return new RectanF(minX, minY, maxX - minX, maxY - minY);
        }

        public static Vector2 GetCentroid(List<Vector2> vertices)
        {   // calculates the centroid of a polygon defined by its vertices
            float x = 0, y = 0;
            foreach (var v in vertices)
            {
                x += (float)v.X;
                y += (float)v.Y;
            }
            return new Vector2(x / vertices.Count, y / vertices.Count);
        }

        public static bool IsPointInPolygon(List<Vector2> polygon, Vector2 point)
        {   // checks if a point is inside a polygon using the ray-casting algorithm
            int n = polygon.Count;
            bool inside = false;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                if (polygon[i].Y > point.Y != polygon[j].Y > point.Y &&
                    point.X < (polygon[j].X - polygon[i].X) * (point.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) + polygon[i].X)
                {
                    inside = !inside;
                }
            }
            return inside;
        }
        
        public static List<Vector2> NormalizeVertices(List<Vector2> vertices, Vector2 origin)
        {   // normalizes vertices by subtracting the origin point
            return vertices.Select(v => v - origin).ToList(); // normalize means shifting all vertices so that the origin is at (0,0)
        }

        public static List<Vector2> ScaleVertices(RectanF bounds, List<Vector2> normalizedVertices, SizeF picboxSize)
        {
            float scaleX = picboxSize.Width / bounds.Width;
            float scaleY = picboxSize.Height / bounds.Height;
            float scale = Math.Min(scaleX, scaleY) * 0.95f; // 95% of the available space to avoid clipping
            return normalizedVertices.Select(v => v * scale).ToList();
        }

        public static List<Vector2> ApplyPlacementTransform(List<Vector2> originalPoints, PartPlacement placement)
        {
            float angleRadians = (float)(placement.Rotation * Math.PI / 180);
            float cosTheta = (float)Math.Cos(angleRadians);
            float sinTheta = (float)Math.Sin(angleRadians);
            var transformedPoints = new List<Vector2>();

            foreach (var point in originalPoints)
            {
                // Apply rotation
                float xRotated = (float)(point.X * cosTheta - point.Y * sinTheta);
                float yRotated = (float)(point.X * sinTheta + point.Y * cosTheta);
                // Apply translation
                float xFinal = xRotated + (float)placement.X;
                float yFinal = yRotated + (float)placement.Y;
                // Add the transformed point to the list
                transformedPoints.Add(new Vector2(xFinal, yFinal));
            }

            return transformedPoints;
        }

        public static List<Vector2> CleanVertices(List<Vector2> points)
        {
            if (points == null || points.Count < 2) return points!;

            var cleaned = new List<Vector2>(points.Count);
           
            for (int i = 0; i < points.Count; i++) // only remove exact consecutive duplicates (minimal)
            {
                var curr = points[i];
                if (cleaned.Count == 0 || !curr.Equals(cleaned[^1]))
                    cleaned.Add(curr);
            }
            
            if (cleaned.Count >= 2 && !cleaned[0].Equals(cleaned[^1]))
                cleaned.Add(cleaned[0]); // ensure closed (but don’t add duplicates)

            return cleaned;
        }

        public static List<Vector2> EnsureWinding(List<Vector2> points, bool mustBeCCW) // NO need to guess CW vs CCW correctly. 
        { // It just needs to produce correct geometry; pipeline will normalize + fix winding.
          // remove closing point, reverse safely, re-close once.

            if (points == null || points.Count < 3) return points!; // fix guard

            // If already closed (last == first), temporarily remove the last point.
            bool wasClosed = points.Count > 2 && points.First().Equals(points.Last());
            if (wasClosed) points.RemoveAt(points.Count - 1);

            // Now points is "open" for area calculation. Calculate signed area to determine winding direction.
            double signedArea = 0;
            for (int i = 0; i < points.Count; i++)
            {
                var curr = points[i];
                var next = points[(i + 1) % points.Count]; // wrap around to first point
                signedArea += curr.X * next.Y - next.X * curr.Y;
            }

            bool isCCW = signedArea > 0;
            bool shouldReverse = mustBeCCW && !isCCW || !mustBeCCW && isCCW; // if we want CCW but it's currently CW, or if we want CW but it's currently CCW, then we should reverse.

            if (shouldReverse) points.Reverse();

            points.Add(points[0]); // ensure closed loop (but don’t add duplicates since we already removed any duplicate last point at the start)

            return points;
        }
    }
}
