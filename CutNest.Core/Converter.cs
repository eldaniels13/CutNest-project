using DeepNestLib;
using netDxf;

namespace CutNest.Core
{
    public class Converter
    {        
        public static NoFitPolygon ConvertPartToNfp(Part part) //Converts <netDxf.Vector2> to DeepNestLib.SvgPoint[]
        {   
            // convert outer shape List<Vector2> to SvgPoint[]
            SvgPoint[] outerShape = part.OuterShape?
                .Select(v => new SvgPoint(v.X, v.Y))                //Converts each netDxf.Vector2 to SvgPoint
                .ToArray() ?? Array.Empty<SvgPoint>();              //Uses the null-coalescing operator (??) to safely handle missing shapes

            // convert inner shapes to children NoFitPolygon
            var innerShapes = part.InnerShapes                      //Iterates over all inner hole shapes
                .Select(inner =>
                {
                    var reversed = inner.ToList();
                    reversed.Reverse();
                    return new NoFitPolygon(reversed.Select(v => new SvgPoint(v.X, v.Y))); //Converts each inner shape to NoFitPolygon
                })
                .Cast<INfp>()                                       //Casts to INfp because Children expects that type
                .ToList();

            // create the outer NoFitPolygon with its children
            var nfp = new NoFitPolygon(outerShape)                  //Initializes the outer shape points
            {
                Name = part.FileName ?? "Unnamed Part",             //Name default if null
                Children = innerShapes                             //List of inner shapes as children
            };

            return nfp;                                             // return the NoFitPolygon
        }

        public static List<Part> ConvertNfpToParts(IEnumerable<NoFitPolygon> nfps) //Converts List<NoFitPolygon> to List<Part>
        {
            return nfps.Select(nfp => new Part
            {
                ID = nfp.Id,                                      //Set the unique ID
                FileName = nfp.Name,                              //Set the name
                OuterShape = nfp.Points.Select(p => new Vector2(p.X, p.Y)).ToList(), //Convert outer shape points
                InnerShapes = nfp.Children
                         .OfType<NoFitPolygon>()
                         .Select(child => child.Points.Select(p => new Vector2(p.X, p.Y)).ToList())
                         .ToList(),
                NestablePolygon = nfp //Set the nestable polygon
            }).ToList();                                         //Return the list of parts
        }
    }
}
