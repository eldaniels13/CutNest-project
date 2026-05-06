using DeepNestLib;
using DeepNestLib.Placement;
using System.Diagnostics;
using static CutNest.Core.Converter;

namespace CutNest.Core
{
    public static class NestingLogic
    {        
        public static async Task<NestResult?> RunNestingAsync(
            IEnumerable<Part> parts, 
            NestingSettings settings)
        {
            if (parts == null ) throw new ArgumentNullException(nameof(parts));
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            var context = NestingManager.Context ?? throw new InvalidOperationException("NestingContext not initialized."); //Fresh context per run 

            Dbg.Log($"[Run] parts={parts.Count()} W={settings.SheetWidth} H={settings.SheetHeight} " +
                                  $"Spacing={settings.Spacing} Iter={settings.Iterations} Rot={settings.AllowRotation} Flip={settings.AllowFlipping}");
            Dbg.Log($"[Run] UseParallel={NestingManager.Config.UseParallel} UseDllImport={NestingManager.Config.UseDllImport} " +
                              $"PopSize={NestingManager.Config.PopulationSize} OffsetTreePhase={NestingManager.Config.OffsetTreePhase}");
            
            var swTotal = Stopwatch.StartNew();

            Dbg.Log($"[Run] Before add: Sheets={context.Sheets.Count}, Polygons={context.Polygons.Count}");

            return await Task.Run(async () =>
            {
                context.Sheets.Clear();
                context.Sheets.Add(Sheet.NewSheet(1, (int)settings.SheetWidth, (int)settings.SheetHeight));
                
                context.Polygons.Clear();
                int srcIndex = 0;
                foreach (var part in parts) // add parts to the nesting context
                {
                    // ensure each part has its own NoFitPolygon instance and keep that instance on the Part
                    var nfp = part.NestablePolygon as NoFitPolygon ?? ConvertPartToNfp(part);
                    if (nfp == null || nfp.Points == null || nfp.Points.Length < 3) continue;

                    nfp.Source = srcIndex++; // give each distinct part a source value to keep grouping sane
                    part.NestablePolygon = nfp; // critical to keep the Part linked to its NoFitPolygon
                    context.Polygons.Add(nfp); // Add all parts (use existing NestablePolygon if already built)
                }
                
                Dbg.Log($"[Run] After add: Sheets={context.Sheets.Count}, Polygons={context.Polygons.Count}");

                if (context.Polygons.Count == 0) { return null; }
                
                var sw = Stopwatch.StartNew();

                await context.StartNest().ConfigureAwait(false); // start nesting process
                
                Dbg.Log($"[Run] StartNest() took {sw.ElapsedMilliseconds} ms");

                int iterations = Math.Max(1, settings.Iterations);
                
                Dbg.Log($"[Run] Iterations={iterations}");

                for (int i = 0; i < iterations; i++)
                {
                    Dbg.Log($"Iter {i + 1} / {iterations} (Population {context.State!.Population})");
                    await context.NestIterate(NestingManager.Config); // run the next generation of the nesting algorithm
                    
                    Dbg.Log($"[Run] NestIterate {i + 1}/{iterations} in {sw.ElapsedMilliseconds} ms; " +
                                              $"TopCount={context.State?.TopNestResults?.Count}");
                }

                var top = context.State?.TopNestResults.Top as NestResult; //get best
                
                if (top != null)
                {
                    context.AssignPlacement(top); // ensure the top result is assigned to the context
                    Dbg.Log($"Nesting complete. Best utilization: {top.MaterialUtilization:P2}");
                }

                Dbg.Log(top == null
                        ? $"[Run] Top=<null>; Total={swTotal.ElapsedMilliseconds} ms"
                        : $"[Run] Top ok: Fitness={top.Fitness:F4} Sheets={top.UsedSheets.Count} Placed={top.TotalPlacedCount}; Total={swTotal.ElapsedMilliseconds} ms");

                return top;// Retrieve the best nest result
            });
        }
    }
}
