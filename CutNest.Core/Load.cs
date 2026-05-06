using netDxf;
using static CutNest.Core.Parsing;

namespace CutNest.Core
{
    public static class Load
    {
        // The goal is to collect DXF files from a specified directory,
        // parse them into parts using a provided parsing function,
        // log the results via Dbg.Log([LOAD]) and [LOAD:SKIP]
        // to finally return parsed parts (UI applies to global state).

        public sealed class LoadResult // Class for summarizing the results of loading files.
        {
            public Part[] Parts { get; set; } = Array.Empty<Part>(); // the parts loaded from the files (can be empty if all files had errors or no files found)
            public int FilesFound { get; set; } // how many files were found (retrieved by folder browser or sql query)
            public int FilesParsedOk { get; set; } // how many files parsed successfully (ParseResult.Success == true)
            public int FilesWithErrors { get; set; } // how many files had errors during parsing
            public int PartsLoaded { get; set; } // total sum of parts loaded from all files
            public int EntitiesSkipped { get; set; } // total entities skipped across all files
            public string UiUpdateNote { get; set; } = string.Empty; // note to show in UI after load
        }

        public static LoadResult LoadFiles(
            IEnumerable<string> files,
            Func<DxfDocument, ParseResult> parsePart)
        {
            // Step1: prepare all local variables and get files in the specified directory
            List<Part>? parts = null; // lazy allocation avoids creating an empty list if no files are found or all files have errors
            int filesParsedOk = 0, filesWithErrors = 0, entitiesSkipped = 0;
            var filesFound = ResolveDxfFiles(files).ToArray();

            if (filesFound.Length == 0)
            {
                Dbg.Log("[LOAD:SKIP] No DXF files found.");
                return new LoadResult() { FilesFound = 0, Parts = Array.Empty<Part>(), UiUpdateNote = "No DXF files found." };
            }

            // Step2: Process each DXF file with ParseParts method
            foreach (var file in filesFound)
            {
#if DEBUG
                var sw = System.Diagnostics.Stopwatch.StartNew(); // just for debug
#endif
                ParseResult parseResult;
                try
                {
                    parseResult = parsePart(DxfDocument.Load(file));
                    if (parseResult.Success) filesParsedOk++;
                    else filesWithErrors++;
                }
                catch(Exception ex)
                {
                    filesWithErrors++;
                    Dbg.Log($"[LOAD:ERR] {file} -> {ex.GetType().Name}: {ex.Message}");
                    continue; //avoid allocations; skip this file cleanly after logging error
                }
#if DEBUG
                sw.Stop(); // just for debug
#endif
                Dbg.Log($"[PARSE] DONE  {Path.GetFileName(file)} in {sw.ElapsedMilliseconds} ms");

                // Step3: Collect parts locally so UI will apply
                if (parseResult.Parts.Count > 0) // guard avoids allocating list when file yielded no parts.
                {
                    parts ??= new List<Part>(); // allocate only on first non-empty result; minimal allocations.
                    foreach (var part in parseResult.Parts)
                    {
                        part.FileName = Path.GetFileName(file);

                        // per-part counters describes the part itself (not file-level skips)
                        part.EntitiesTotal = 1 + (part.InnerShapes?.Count ?? 0);
                        part.EntitiesSkipped = 0;
                        
                        parts.Add(part); // local collection
                    }
                }

                entitiesSkipped += parseResult.EntitiesSkipped;
                
                Dbg.Log($"[LOAD] {Path.GetFileName(file)} | parts={parseResult.Parts.Count} | kept={parseResult.EntitiesKept} | skipped={parseResult.EntitiesSkipped} | {parseResult.SummaryNote}");
                
                if (parseResult.SkipDetails?.Count > 0)
                    foreach (var detail in parseResult.SkipDetails)
                        Dbg.Log($"[LOAD:SKIP] {Path.GetFileName(file)} -> {detail}");
            }

            // Step4: finalize loaded parts once (single allocation when non-empty)
            var loadedParts = parts != null ? parts.ToArray() : Array.Empty<Part>(); // avoids allocations when empty. (single allocation for array when non-empty)

            if (loadedParts.Length > 0)
                Dbg.Log($"[LOAD] Total parts loaded: {loadedParts.Length}");
            else
                Dbg.Log("[LOAD:SKIP] No parts were loaded from the provided DXF files.");
            
            return new LoadResult()
            {
                Parts = loadedParts, // parsed parts return to UI
                FilesFound = filesFound.Length,
                FilesParsedOk = filesParsedOk,
                FilesWithErrors = filesWithErrors,
                PartsLoaded = loadedParts.Length,
                EntitiesSkipped = entitiesSkipped,
                UiUpdateNote = $"Successfully loaded {loadedParts.Length} parts from {filesFound.Length} files. {filesParsedOk} files parsed OK, {filesWithErrors} files had errors."
            };
        }

        private static IEnumerable<string> ResolveDxfFiles(IEnumerable<string> inputs) // Supports: folder paths and/or file paths (SQL results, queue results, etc.)
        {
            if (inputs == null) yield break;

            foreach (var raw in inputs)
            {
                if (string.IsNullOrWhiteSpace(raw))
                    continue;

                var p = raw.Trim();

                if (Directory.Exists(p))
                {
                    foreach (var f in Directory.EnumerateFiles(p, "*.dxf", SearchOption.TopDirectoryOnly))
                        yield return f;

                    continue;
                }

                if (File.Exists(p) && Path.GetExtension(p).Equals(".dxf", StringComparison.OrdinalIgnoreCase))
                    yield return p;
            }
        }
    }
}