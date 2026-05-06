using DeepNestLib;
using DeepNestLib.Placement;
using netDxf;
using netDxf.Entities;

namespace CutNest.Core
{
    // This class handles exporting the nested result to various formats (DXF, PMAC, SVG, etc.)
    // Each export method takes the NestResult and converts it to the desired format, handling coordinate transformations as needed.
    // Expandable to support additional formats in the future.
    public class Export
    {
        // Exports the nested parts to a DXF file, applying necessary coordinate transformations to account for differences between Windows Forms and DXF coordinate systems.
        public static void ExportToDxf(NestResult nestResult, string outputPath)
        {
            var dxf = new DxfDocument(); // Create a new DXF document
            // Add each part as a Polyline2D entity
            foreach (var sheet in nestResult.UsedSheets)
            {//Windows Forms (GDI+) PictureBox uses a Y-axis that grows downwards (origin = top-left).DXF (CAD) format uses a Y-axis that grows upwards (origin = bottom-left). That's why we flippin'
                var sheetBounds = Geometry.GetBounds(sheet.PartPlacements //bounds must reflect rotation too, so we get the geometry after placement transforms
                    .Where(p => p.Part is NoFitPolygon nfp && nfp.Points != null && p is PartPlacement)
                    .SelectMany(p =>
                    {
                        var pp = (PartPlacement)p;
                        var nfp = (NoFitPolygon)p.Part;
                        var localParts = nfp.Points.Select(pt => new Vector2(pt.X, pt.Y)).ToList(); // get local geometry
                        return Geometry.ApplyPlacementTransform(localParts, pp);
                    })
                    .ToList());

                foreach (var placement in sheet.PartPlacements)
                {
                    if (placement.Part is not NoFitPolygon nfp || nfp.Points == null) continue;
                    if (placement is not PartPlacement pp) continue; // placement itself carries rotation/translation info
                    var part = Converter.ConvertNfpToParts(new[] { nfp }).First(); // Convert local NFP 
                    var outerPlaced = Geometry.ApplyPlacementTransform(part.OuterShape!, pp); // Apply placement transform to get global coordinates

                    var flippedOuter = outerPlaced
                        .Select(p => new Vector2(p.X, sheetBounds.Height - p.Y)) // Flip Y-coordinates
                        .ToList();

                    dxf.Entities.Add(new Polyline2D(flippedOuter, true)); // Add the outer shape to the DXF
                    // Add inner shapes as holes
                    foreach (var hole in part.InnerShapes)
                    {
                        var holePlaced = Geometry.ApplyPlacementTransform(hole, pp); // Apply placement transform to get global coordinates for the hole
                        var flippedHole = holePlaced
                            .Select(p => new Vector2(p.X, sheetBounds.Height - p.Y)) // Flip Y-coordinates
                            .ToList();
                        dxf.Entities.Add(new Polyline2D(flippedHole, true)); // Add the hole to the DXF
                    }
                }
            }
            dxf.Save(outputPath); // Save the DXF document to the selected file (core writes, UI reports success/failure).
        }

        public static void ExportToPmac(NestResult nestResult, string outputPath)
        {
            using StreamWriter writer = new StreamWriter(outputPath); // Open the file for writing

            foreach (var placement in nestResult.UsedSheets.SelectMany(sheet => sheet.PartPlacements))
            {
                if (placement.Part is not NoFitPolygon nfp || nfp.Points == null) continue;
                if (placement is not PartPlacement pp) continue;

                var part = Converter.ConvertNfpToParts(new[] { nfp }).First();
                var outer = Geometry.ApplyPlacementTransform(part.OuterShape!, pp); // rotation + translation

                writer.WriteLine($"# Part ID: {part.ID}"); // Write the header

                foreach (var point in outer)
                {
                    writer.WriteLine($"X{point.X:0.###} Y{point.Y:0.###}");
                }

                writer.WriteLine("ENDPART");

                if (part.InnerShapes != null && part.InnerShapes.Count > 0)
                {
                    for (int i = 0; i < part.InnerShapes.Count; i++)
                    {
                        var inner = Geometry.ApplyPlacementTransform(part.InnerShapes[i], pp); // safe + rotated
                        writer.WriteLine($"# Hole {i + 1} for Part ID: {part.ID}");
                        foreach (var point in inner)
                            writer.WriteLine($"X{point.X:0.###} Y{point.Y:0.###}");
                        
                        writer.WriteLine("ENDHOLE");
                    }
                }
            }
        }

        //public static void ExportToSvg(NestResult nestResult)
        //{
        //    using SaveFileDialog sfd = new SaveFileDialog
        //    {
        //        Filter = "SVG Files (*.svg)|*.svg",
        //        FileName = "NestedPartsOutput.svg",
        //        Title = "nested_output.svg"
        //    };
        //    if (sfd.ShowDialog() != DialogResult.OK) return;
        //    using StreamWriter writer = new StreamWriter(sfd.FileName);
        //    writer.WriteLine(@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""no""?>");
        //    writer.WriteLine(@"<svg xmlns=""http://www.w3.org/2000/svg"" version=""1.1"">");
        //    foreach (var sheet in nestResult.UsedSheets)
        //    {
        //        foreach (var placement in sheet.PartPlacements)
        //        {
        //            var part = Parts.FirstOrDefault(p => p.ID == placement.Part.Id);
        //            if (part == null) continue;
        //            var outer = ApplyPlacementTransform(part.OuterShape!, placement as PartPlacement);
        //            writer.WriteLine($@"  <polygon points=""{string.Join(" ", outer.Select(p => $"{p.X},{p.Y}"))}"" style=""fill:none;stroke:black;stroke-width:1"" />");
        //            if (part.InnerShapes != null && part.InnerShapes.Count > 0)
        //            {
        //                for (int i = 0; i < part.InnerShapes.Count; i++)
        //                {
        //                    var inner = ApplyPlacementTransform(part.InnerShapes[i], placement as PartPlacement);
        //                    //inner.Reverse(); // optional, if direction matters
        //                    writer.WriteLine($@"  <polygon points=""{string.Join(" ", inner.Select(p => $"{p.X},{p.Y}"))}"" style=""fill:none;stroke:red;stroke-width:1"" />");
        //                }
        //            }
        //        }
        //    }
        //    writer.WriteLine("</svg>");
        //    MessageBox.Show("Export to SVG completed");
        //}
    }
}
