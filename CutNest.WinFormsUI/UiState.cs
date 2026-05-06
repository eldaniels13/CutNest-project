namespace CutNest.WinFormsUI
{
    public sealed class UiState
    {
        public int currentDrawingIndex { get; set; } // This variable keeps track of the currently displayed drawing index
        public bool nestingDone { get; set; } // Flag to indicate if nesting is done            
        public bool showingNestResult { get; set; } // Flag to indicate if the nest result is being displayed
        public const float SCALE_FACTOR = 0.95f; // Scale factor for rendering parts and nest results.

        public void ResetUiState()
        {
            currentDrawingIndex = 0;
            nestingDone = false;
            showingNestResult = false;
        }
    }
}
