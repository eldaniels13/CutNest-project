using DeepNestLib;
using CutNest.Core.Abstractions;
using CutNest.Core;

namespace CutNest.Core
{
    public class NestingSettings
    {
        // User-facing parameters
        // Sheet Parameters
        public float SheetWidth { get; set; } = 1800;  // Default ≈ 6ft
        public float SheetHeight { get; set; } = 1200; // Default ≈ 4ft
        public float Spacing { get; set; } = 3.0f;     // mm
        // Nesting Behavior
        public int Iterations { get; set; } = 1;       // Fast default
        public bool AllowRotation { get; set; } = true; //
        public bool AllowFlipping { get; set; } = true;
        // Output Options
        public int SaveAsFileTypeIndex { get; set; } = 0; // 0=DXF, 1=SVG, 2=PDF

        // Advanced parameters (not exposed in UI)
        // Parallelism
        public bool UseParallel { get; set; } = true; // single-thread can avoid TPL deadlocks in Pmap (true)
        public int ParallelNests { get; set; } = Environment.ProcessorCount; // sensible default minimum
        // Minkowski / geometry processing
        public bool UseMinkowskiDll { get; set; } = true; // DNL can use Clipper only, but Minkowski is faster for complex parts
        public bool UseMinkowskiCache { get; set; } = true; // caching is good unless parts are very different (true)
        public bool OffsetTreePhase { get; set; } = true; //
        public bool UseHoles { get; set; } = true; // holes can be slow to process (false)
        // Genetic Algorithm Parameters (nice to adjust)
        public int PopulationSize { get; set; } = 10; // Minimum viable population
        public int ProcreationTimeout { get; set; } = 3; // ms

    }
    public static class NestingManager //Manager that bridges app settings into DeepNestLib config.
    {
        private static SvgNestConfig _config = new();
        public static ISvgNestConfig Config => _config;
        public static NestingContext? Context { get; private set; }
        public static NestingSettings Settings { get; private set; } = new NestingSettings();
        
        public static void RegenerateContext(NestingSettings settings, IUserPrompter prompter) //Regenerate the context and ensure settings are correctly mapped.
        {
            _ = prompter ?? throw new ArgumentNullException(nameof(prompter)); // guard against null prompter
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));

            // Map app settings to DNL config
            _config = new SvgNestConfig
            {
                // user-facing parameters
                Rotations = settings.AllowRotation ? 4 : 1,// Rotations: 1 = 0°, 4 = 0/90/180/270
                Spacing = settings.Spacing,
                UseDllImport = settings.UseMinkowskiDll,
                // Performance
                UseParallel = settings.UseParallel,
                UseMinkowskiCache = settings.UseMinkowskiCache,
                OffsetTreePhase = settings.OffsetTreePhase,
                ParallelNests = Math.Max(1, settings.ParallelNests), // Timeout for procreation (ms) — keep reasonable default
                // Genetic Algorithm
                PopulationSize = Math.Max(10, settings.PopulationSize), // ensure sensible minimum
                ProcreationTimeout = Math.Max(0, settings.ProcreationTimeout),
                 
                ExploreConcave = false,
                UseHoles = settings.UseHoles, //(true)
                ShowPartPositions = false,
                
            };
            // NMS = Nesting Manager Settings
            Dbg.Log($"[NMS] Sheet: {settings.SheetWidth} x {settings.SheetHeight} mm, Spacing={settings.Spacing}");
            Dbg.Log($"[NMS] Iterations: {settings.Iterations}");
            Dbg.Log($"[NMS] Rotation: {(settings.AllowRotation ? "Enabled (0/90/180/270)" : "Disabled (0° only)")}");
            Dbg.Log($"[NMS] Flipping: {(settings.AllowFlipping ? "Enabled" : "Disabled")}");
            Dbg.Log($"[NMS] Output type: {settings.SaveAsFileTypeIndex} (0=DXF,1=SVG,2=PDF)");
            Dbg.Log($"[NMS] Parallel: {settings.UseParallel}, Threads={settings.ParallelNests}");
            Dbg.Log($"[NMS] Minkowski DLL: {settings.UseMinkowskiDll}, Cache={settings.UseMinkowskiCache}, OffsetTree={settings.OffsetTreePhase}");
            Dbg.Log($"[NMS] Genetic Algorithm: Population={_config.PopulationSize}, Timeout={_config.ProcreationTimeout}ms");
            Dbg.Log($"[NMS] Use Holes: {settings.UseHoles}");

            // for UI feedback, progress display etc
            var dispathcer = new InlineDispatcherService();
            var topConfig = new InlineTopNestResultsConfig();
            Context = new NestingContext(
                new InlineMessageService(prompter),
                new InlineProgressDisplayer(prompter),
                new NestState(topConfig, dispathcer),
                _config);
        }
    }
}