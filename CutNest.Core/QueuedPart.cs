namespace CutNest.Core
{
    public class QueuedPart
    {
        public string Cannopy { get; init; } = "";
        public string Fabric { get; init; } = "";
        public string Color { get; init; } = "";
        public string Status { get; init; } = "";
        public string PartNo { get; init; } = "";
        public int Quantity { get; init; }
        public double MinX { get; init; }
        public double MaxX { get; init; }
        public double MinY { get; init; }
        public double MaxY { get; init; }

        public string? DxfPath { get; set; } 
        public bool FitsInWindow(int winW, int winH)
        {
            var w = MaxX - MinX;
            var h = MaxY - MinY;
            return w <= winW && h <= winH;
        }
    }
}