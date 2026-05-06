using System.Diagnostics;

namespace CutNest.Core
{
    // Debug-only helper methods for development and troubleshooting.
    // In Realse builds, calls to Dbg.Log(...) are removed by the compiler.
    public class Dbg
    {
        [Conditional("DEBUG")]
        public static void Log(string message)
        {
            Console.WriteLine($"[DEBUG] {message}"); // when running standalone EXE.

            Debug.WriteLine($"[DEBUG] {message}"); // when running in Visual Studio.
        }

        [Conditional("DEBUG")]
        public static void Log(Exception ex, string? context = null)
        {
            var prefix = string.IsNullOrWhiteSpace(context) ? "" : $"[{context}] ";
            Log($"{prefix + ex}");
        }
    }
}
