using netDxf;
using static CutNest.Core.Converter;
using static CutNest.Core.Geometry;

namespace CutNest.Core
{
    public static class Parsing
    {
        // DXF -> Part parsing only (no UI, no rendering).
        // Responsible for: entity extraction, cleanup, hole detection, normalization, bounds, NestablePolygon creation.
        // ParseResult represents one DXF file parse result (file -> many entities -> x parts).
        // File -> Entities -> Raw Vertices -> Normalized Shapes (outer + inners) -> Part (with bounds + NestablePolygon)
        public class ParseResult // This class represents the result of parsing a Part.
        {
            public List<Part> Parts { get; set; } = new(); // List of parts associated with this parse result
            public string? EntityType { get; set; } // Type of the entity (e.g., "Line", "Circle", "Polyline2D")
            public List<Vector2>? Vertices { get; set; } // valid if not null && Vertices.Count >= 3
            public string? SkipReason { get; set; }

            public int EntitiesTotal { get; set; }
            public int EntitiesKept { get; set; }
            public int EntitiesSkipped { get; set; }
            public bool Success { get; set; } // True if file produced at least one valid part
            public List<string> SkipDetails { get; set; } = new(); // one entry per skipped entity or rule
            public string SummaryNote { get; set; } = ""; // one-line note for [LOAD] row
        }
        public static ParseResult ParsePart(DxfDocument dxf)
        {
            var result = new ParseResult();
            var rawVertices = new List<List<Vector2>>();
            var skippedEntities = new List<string>();
            int keptEntities = 0, skippedCount = 0;

            //STEP 1 && 2: Extract all valid entities to make raw vertices
            foreach (var entity in dxf.Entities.All)
            {
                var parse = IdentifyEntityType(entity); //returns its vertices or SkipReason

                if (parse.Vertices != null
                    && parse.Vertices.Count >= 3 //important for polygon validity (must have at least 3 points)
                    && string.IsNullOrEmpty(parse.SkipReason))
                {
                    var verts = new List<Vector2>(parse.Vertices);
                    
                    if (!verts.First().Equals(verts.Last()))
                    {
                        verts.Add(verts.First());
                    }

                    rawVertices.Add(CleanVertices(verts));
                    keptEntities++;
                }
                else
                {
                    skippedEntities.Add(!string.IsNullOrEmpty(parse.SkipReason)
                        ? $"{parse.EntityType} ({parse.SkipReason})"
                        : parse.EntityType ?? "Unknown");
                    skippedCount++;
                }
            }

            //Step 3: prep (normalize, hole-detect, etc.)
            var parts = new List<Part>();
            var usedAsInner = new HashSet<int>(); // index-based tracking (no hash collisions)

            for (int si = 0; si < rawVertices.Count; si++)
            {
                if (usedAsInner.Contains(si)) continue;
                var shape = rawVertices[si];

                var centroid = GetCentroid(shape); // get centroid for normalization
                var normalizedOuter = NormalizeVertices(shape, centroid); // normalize to coordinates (0,0)
                normalizedOuter = EnsureWinding(normalizedOuter, mustBeCCW: true); // ensure CCW winding for outer

                // detect inners and normalize relative to outer centroid
                var inners = new List<List<Vector2>>();
                for (int ii = 0; ii < rawVertices.Count; ii++)
                {
                    if (ii == si) continue;
                    var inner = rawVertices[ii];

                    if (inner.All(p => IsPointInPolygon(shape, p)))
                    {
                        inners.Add(inner);
                        usedAsInner.Add(ii);
                    }
                }

                var normalizedInners = inners
                    .Select(inner =>
                    {
                        var norm = NormalizeVertices(inner, centroid);
                        return EnsureWinding(norm, mustBeCCW: false);
                    })
                    .ToList();
                
                // compute bounds from union of outer + all inners
                var allVertices = new List<Vector2>(normalizedOuter);
                normalizedInners.ForEach(inner => allVertices.AddRange(inner));
                var bounds = GetBounds(allVertices);

                //Step 4 && 5: retrieve displayable parts + convert to nestable parts
                var part = new Part
                {
                    OuterShape = normalizedOuter,
                    InnerShapes = normalizedInners,
                    Bounds = bounds,
                    NestablePolygon = null! // to be set below
                };

                part.NestablePolygon = ConvertPartToNfp(part);
                parts.Add(part);

                Dbg.Log($"[ParseParts] Polygon ready: Outer={normalizedOuter.Count}, Inners={normalizedInners.Count}");
            }

            // Step 4: Build sumary info
            result.EntitiesTotal = keptEntities + skippedCount; // per file entity count
            result.EntitiesKept = keptEntities;
            result.EntitiesSkipped = skippedCount;
            result.Success = parts.Count > 0;
            result.SkipDetails = skippedEntities.Distinct().ToList(); // unique skip reasons to avoid spam
            result.SummaryNote = result.Success
                ? "OK"
                : result.EntitiesTotal == 0
                    ? "No entities found"
                    : "No valid closed polylines";
            
            result.Parts = parts; // parsed parts
            return result;
        }
    }
}