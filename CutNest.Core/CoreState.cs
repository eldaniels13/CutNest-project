using DeepNestLib.Placement;

namespace CutNest.Core
{
    public sealed class CoreState
    {
        public List<Part> Parts { get; } = new(); // Unique source of truth for all loaded parts
        public NestResult? TopNestResult { get; set; } // global nest result

        public void ResetCoreState()
        {
            Parts.Clear();
            TopNestResult = null;
        }
    }
}
