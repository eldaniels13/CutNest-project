using netDxf;
using static CutNest.Core.Geometry;
using static CutNest.Core.Converter;
using CutNest.Core;
using DeepNestLib;
using DeepNestLib.Placement;

namespace CutNest.WinFormsUI
{
    public static class Rendering
    {
        // Rendering only (PictureBox drawing). No DXF parsing.
        public static void DisplaySinglePart(Part part, PictureBox picbox)
        {
            if (part == null) return;
            if (part.OuterShape == null || part.OuterShape.Count < 3) return;

            using var bmp = new Bitmap(picbox.Width, picbox.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var outerPen = new Pen(Color.Green, 1.5f))
            using (var innerPen = new Pen(Color.Blue, 1.5f))
            using (var boxPen = new Pen(Color.Black, 1.5f))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Combine all display vertices (outer + all holes)
                var allVertices = part.InnerShapes != null && part.InnerShapes.Count > 0
                    ? part.OuterShape.Concat(part.InnerShapes.SelectMany(h => h)).ToList()
                    : part.OuterShape;

                var bounds = GetBounds(allVertices);
                float flipYBase = bounds.Y + bounds.Height;
                if (bounds.Width <= 0 || bounds.Height <= 0) return;

                // Scale to fit and center
                float scale = 0.95f * Math.Min(
                    picbox.Width / bounds.Width,
                    picbox.Height / bounds.Height);

                // Translate so the scaled bounds are centered in the PictureBox
                float offsetX = (picbox.Width - bounds.Width * scale) / 2f - bounds.X * scale;
                float offsetY = (picbox.Height - bounds.Height * scale) / 2f;

                // Draw outer
                DrawPolygon(g, outerPen, part.OuterShape, offsetX, offsetY, scale, flipYBase);

                // Draw holes
                if (part.InnerShapes != null)
                {
                    foreach (var hole in part.InnerShapes)
                        DrawPolygon(g, innerPen, hole, offsetX, offsetY, scale, flipYBase);
                }

                // Draw bounding box (scaled)
                g.DrawRectangle(boxPen,
                    offsetX + bounds.X * scale,
                    offsetY,
                    bounds.Width * scale,
                    bounds.Height * scale);
            }

            picbox.Image?.Dispose();
            picbox.Image = (Bitmap)bmp.Clone(); // keep the image alive after disposing bmp
            //LabelInfo.Text =
            //    $"Displaying part '{part.FileName}'\n" +
            //    $"Showing part {currentDrawingIndex + 1} of {Parts.Count}\n" +
            //    $"Width: {part.Bounds.Width:F2}, Height: {part.Bounds.Height:F2}";
        }

        private static void DrawPolygon(Graphics g, Pen pen, IEnumerable<Vector2> vertices, float offsetX, float offsetY, float scale, float flipYBase)
        {
            var pts = vertices
                .Select(v => new PointF(
                    (float)(offsetX + v.X * scale),
                    (float)(offsetY + (flipYBase - v.Y) * scale)))
                .ToList();

            for (int i = 0; i < pts.Count; i++)
                g.DrawLine(pen, pts[i], pts[(i + 1) % pts.Count]);
        }

        public static void DisplayNestResult(NestResult nestResult, PictureBox picbox)
        {
            if (nestResult == null) return;
            if (picbox.InvokeRequired)
            {
                picbox.Invoke(new Action(() => DisplayNestResult(nestResult, picbox)));
                return;
            }

            var usedSheets = nestResult.UsedSheets;
            if (usedSheets == null || usedSheets.Count == 0) return;

            Bitmap bmp = new Bitmap(picbox.Width, picbox.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                Pen outerPen = new Pen(Color.Green, 1.5f);
                Pen innerPen = new Pen(Color.Blue, 1.5f);
                Pen boxPen = new Pen(Color.Black, 1.0f);
                Pen sheetPen = new Pen(Color.DarkGray, 1.0f);

                foreach (var sheet in usedSheets)
                {
                    // Collect all part points (with placement applied) to compute bounds
                    var allPoints = new List<Vector2>();
                    foreach (var placement in sheet.PartPlacements)
                    {
                        if (placement.Part is not NoFitPolygon nfp) continue;
                        var shiftedNfp = (NoFitPolygon)nfp.Shift(placement.X, placement.Y);
                        var part = ConvertNfpToParts(new[] { shiftedNfp }).First();

                        allPoints.AddRange(part.OuterShape);
                        foreach (var hole in part.InnerShapes)
                            allPoints.AddRange(hole);
                    }
                    if (allPoints.Count == 0) continue;

                    var bounds = GetBounds(allPoints);
                    float scale = 0.95f * Math.Min(
                        picbox.Width / bounds.Width,
                        picbox.Height / bounds.Height);
                    float offsetX = (picbox.Width - bounds.Width * scale) / 2f;
                    float offsetY = (picbox.Height - bounds.Height * scale) / 2f;

                    // Draw sheet bounding box
                    g.DrawRectangle(sheetPen,
                        offsetX, offsetY,
                        bounds.Width * scale, bounds.Height * scale);

                    // Draw each part
                    foreach (var placement in sheet.PartPlacements)
                    {
                        if (placement.Part is not NoFitPolygon nfp) continue;
                        var shiftedNfp = (NoFitPolygon)nfp.Shift(placement.X, placement.Y);
                        var part = ConvertNfpToParts(new[] { shiftedNfp }).First();

                        // Outer
                        var outerPts = part.OuterShape
                            .Select(p => new PointF(
                                offsetX + (float)((p.X - bounds.X) * scale),
                                offsetY + (float)((p.Y - bounds.Y) * scale)))
                            .ToArray();
                        g.DrawPolygon(outerPen, outerPts);

                        // Holes
                        foreach (var hole in part.InnerShapes)
                        {
                            var holePts = hole.Select(p => new PointF(
                                    offsetX + (float)((p.X - bounds.X) * scale),
                                    offsetY + (float)((p.Y - bounds.Y) * scale)))
                                .ToArray();
                            g.DrawPolygon(innerPen, holePts);
                        }

                        // Bounding box
                        var partBounds = GetBounds(part.OuterShape);
                        g.DrawRectangle(boxPen,
                            offsetX + (float)((partBounds.X - bounds.X) * scale),
                            offsetY + (float)((partBounds.Y - bounds.Y) * scale),
                            (float)(partBounds.Width * scale),
                            (float)(partBounds.Height * scale));
                    }
                }
            }

            picbox?.Image?.Dispose();
            picbox!.Image = bmp;
        }

    }
}
