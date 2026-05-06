using DeepNestLib;
using netDxf;
namespace CutNest.Core
{    
    public class Part // This class represents a single part.
    {
        // Displayable info
        public int ID { get; set; } // change to match sql maybe part_nom
        public string? FileName { get; set; } // change to match sql and get file path
        public int EntitiesTotal { get; set; } // total entities used to create this part
        public int EntitiesSkipped { get; set; } // total entities skipped when creating this part

        // Geometric info
        public List<Vector2> OuterShape { get; set; } = new();
        public List<List<Vector2>> InnerShapes { get; set; } = new();
        public Geometry.RectanF Bounds { get; set; }
        
        // Nestable info
        public required INfp NestablePolygon { get; set; }

        // SQL info
        public string? part_family { get; set; } // match sql column
        public string? serial { get; set; } // match sql
        public string? part_num { get; set; } // match sql
        public string? color { get; set; } // match sql
        public string? fabric { get; set; } // match sql
        public string? status { get; set; } // match sql
        
    }
}
