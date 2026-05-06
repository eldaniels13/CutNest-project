using DeepNestLib;
using DeepNestLib.Placement;
using CutNest.Core.Abstractions;

// DeepNest integration boundary
// These inline adapters satisfy DeepNestLib without leaking UI concerns into core logic.
// Telemetry/progress is sent to Dbg.Log(...) (DEBUG only).
// Any engine-required user interaction (messages boxes, confirmations) is routed through Prompt.
// Keeping this file small because it should adapt DeepNest to our app, not contain nesting logic itself
namespace CutNest.Core
{
    internal sealed class InlineMessageService : IMessageService
    {
        private readonly IUserPrompter _prompter; // added
        public InlineMessageService(IUserPrompter prompter) => _prompter = prompter; // added
        public void DisplayMessage(string msg) =>
            Dbg.Log(msg);

        public void DisplayMessage(Exception ex)
        {
            Dbg.Log(ex, "DeepNest");
            _prompter.Info("[DeepNest:Error]", ex.Message + // modified
                (ex.InnerException != null ? $"\nInner: {ex.InnerException.Message}" : ""));
        }

        public void DisplayMessageBox(string text, string caption, DeepNestLib.MessageBoxIcon icon) =>
            _prompter.Info(caption, text, icon); // modified

        public DeepNestLib.MessageBoxResult DisplayOkCancel(string text, string caption, DeepNestLib.MessageBoxIcon icon) =>
            _prompter.OkCancel(caption, text, icon) ? DeepNestLib.MessageBoxResult.OK : DeepNestLib.MessageBoxResult.Cancel; // modified

        public DeepNestLib.MessageBoxResult DisplayYesNoCancel(string text, string caption, DeepNestLib.MessageBoxIcon icon) =>
            _prompter.YesNoCancel(caption, text, icon); // modified
    }

    internal sealed class InlineProgressDisplayer : IProgressDisplayer
    {
        private readonly IUserPrompter _prompter;
        public InlineProgressDisplayer(IUserPrompter prompter) => _prompter = prompter;
        public bool IsVisibleSecondaryProgressBar { get; set; }

        public void ClearTransientMessage() { /* no-op */ }

        public void DisplayTransientMessage(string msg) =>
            Dbg.Log(msg);

        public void DisplayMessageBox(string text, string caption, DeepNestLib.MessageBoxIcon icon) =>
            _prompter.Info(caption, text, icon);

        public void UpdateNestsList() { /* no-op */ }

        public void InitialiseUiForStartNest() =>
            Dbg.Log("Nesting started... InitialiseUiForStartNest");

        public Task IncrementLoopProgress(DeepNestLib.ProgressBar progressBar)
        {
            Dbg.Log("Nesting progress... IncrementLoopProgress");
            return Task.CompletedTask;
        }

        public void InitialiseLoopProgress(DeepNestLib.ProgressBar progressBar, int loopMax) { /* no-op */ }

        public void InitialiseLoopProgress(DeepNestLib.ProgressBar progressBar, string transientMessage, int loopMax) =>
            Dbg.Log(transientMessage);

        public void DisplayProgress(DeepNestLib.ProgressBar progressBar, double percentageComplete)
        {
            int percent = (int)(percentageComplete * 100);
            if (percent >= _lastPercentageLogged + 5) //log every 5%
            {
                _lastPercentageLogged = percent;
                Dbg.Log($"Progress Bar [{progressBar}]: {percent}%");
            }
        }
            
        public void DisplayProgress(int currentPopulation, INestResult topNest) =>
            Dbg.Log($"Population: {currentPopulation}, Fitness: {(topNest != null ? topNest.Fitness.ToString("F3") : "n/a")}");

        private int _lastPercentageLogged = -1;
    }

    internal sealed class InlineDispatcherService : IDispatcherService
    {
        public bool InvokeRequired => false;
        public void Invoke(Action callback) => callback();
        public Task InvokeAsync(Action callback) { callback(); return Task.CompletedTask; }
    }

    internal sealed class InlineTopNestResultsConfig : ITopNestResultsConfig
    {
        public int PopulationSize { get; set; } = 50;
        public double TopDiversity { get; set; } = 0.0001;
    }
}
