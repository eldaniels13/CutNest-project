namespace CutNest.Core
{
    public class QueuedPartTranslationResult
    {
        public string SourceO2Path { get; set; } = "";
        public string OutputDxfPath { get; set; } = "";
        public bool TranslationSucceeded { get; set; }
        public string TranslationMessage { get; set; } = "";
    }

    public class QueuePartTranslator
    {
        private readonly string _queueRootPath;
        private readonly string _dxfCachePath;
        private readonly bool _searchSubfolders;

        public QueuePartTranslator(string queueRootPath, string dxfCachePath, bool searchSubfolders)
        {
            _queueRootPath = queueRootPath;
            _dxfCachePath = dxfCachePath;
            _searchSubfolders = searchSubfolders;
            Directory.CreateDirectory(_dxfCachePath); // Cache folder must exist before writing DXFs. CreateDirectory is safe if it already exists.
        }

        public List<QueuedPartTranslationResult> TranslateQueuedO2FilesToDxfCache(IEnumerable<string> o2Paths)
        {
            var results = new List<QueuedPartTranslationResult>(); 
            if (o2Paths == null)
            {
                Dbg.Log($"[QUEUE] No O2 files provided for translation.");
                return results;
            }

            Dbg.Log($"[QUEUE] Cache path at {_dxfCachePath}");
            var converter = new O2BConverter.Core.O2BToDxfConverter();

            foreach (var o2PathRaw in o2Paths)
            {
                var o2Path = (o2PathRaw ?? "").Trim();
                var result = new QueuedPartTranslationResult { SourceO2Path = o2Path };
                
                if (o2Path.Length == 0 || !File.Exists(o2Path))
                {
                    result.TranslationSucceeded = false;
                    result.TranslationMessage = "Source O2 file not found.";
                    results.Add(result);
                    continue; // Skip to next file if current one is invalid
                }

                try
                {
                    var baseName = Path.GetFileNameWithoutExtension(o2Path);
                    var dxfOut = Path.Combine(_dxfCachePath, baseName + ".dxf");

                    //Cache: translate only if missing or older than source
                    if (!File.Exists(dxfOut) || File.GetLastWriteTimeUtc(dxfOut) < File.GetLastWriteTimeUtc(o2Path)) // If DXF exists but the O2* file was modified later -> re-translate
                        converter.ConvertFileAndValidate(o2Path, dxfOut, 0.01); //Otherwise -> reuse cached DXF

                    result.OutputDxfPath = dxfOut;
                    result.TranslationSucceeded = true;
                    result.TranslationMessage = "Translation succeeded.";
                }
                catch (Exception ex)
                {
                    result.TranslationSucceeded = false;
                    result.TranslationMessage = $"Translation failed: {ex.Message}";
                    Dbg.Log($"[QUEUE] TRANSLATE FAIL: {Path.GetFileName(o2Path)} -> {ex.Message}"); //Debug: continue processing other files even if one fails
                }

                results.Add(result);
            }

            return results;
        }
    }
}
