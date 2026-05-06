using System.Data;
using DeepNestLib.Placement;
using CutNest.Core;
using CutNest.Infrastructure.Sql;
using static CutNest.Core.Load;
using static CutNest.Core.Export;
using static CutNest.Core.Parsing;
using static CutNest.Core.NestingLogic;
using static CutNest.WinFormsUI.Rendering;

namespace CutNest.WinFormsUI
{
    // Primary UI window shared by both launch modes (EXE (Application.Run) and AutoCAD plugin (Appication.ShowModelessDialog))
    // Handles loading DXF files from folder or SQL queue, displaying parts, running nesting, and exporting results.
    // It owns the UI state and user interactions (buttons, listbox, labels, picturebox).
    // Delegates core logic to NestingManager and utility methods in HelperMethods.
    // Avoid implementing complex logic here; keep it focused on UI and user flow and heavy lifting in other classes
    // Clears global variables (UI should call this before applying new load)
    public partial class CutNestForm : Form
    {
        private readonly Core.Abstractions.IUserPrompter _prompter = new WinFormsPrompter();
        private readonly CoreState core = new();
        private readonly UiState ui = new();
        public CutNestForm() // CONSTRUCTOR
        {
            InitializeComponent(); // WinForms designer initialization (controls, layout, event handlers)
            DoubleBuffered = true; // Smoother UI rendering by reducing flicker or frequent invalidations (draws everything off-screen first, then flip the finished image onto the screen in one go)
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            // Step1: get folder path from user
            using var fbd = new FolderBrowserDialog // open folder dialog for user to select a folder containing DXF files
            {
                Description = "Select a folder containing DXF files"
            };
            if (fbd.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(fbd.SelectedPath)) // if cancel or empty path
            {
                txtPath.Text = "No folder selected.";
                lstDwgs.DataSource = null;
                labelInfo.Text = "No folder selected.";
                return;
            }

            // Step2: Load and parse DXF files from the selected folder
            core.ResetCoreState();           // Ensures a clean slate for the new load operation and prevents old data from interfering with the new one. UI should call this before applying new load
            ui.ResetUiState();              // Resets any UI-related state (like current index, showingNestResult flag) to default values to ensure the UI behaves correctly with the new data. UI should call this before applying new load
            LoadResult result = LoadFiles( // Core logic moved to CutNest.Core.Load.LoadFiles for better separation of UI logic and Core logic.
                [fbd.SelectedPath],       // keept as array for future extension to multiple folders. Same as new[] { } but simpler syntax.
                parsePart: ParsePart);   // Pass the ParsePart method as a delegate to be called for each DXF file found. This keeps the loading logic flexible and decoupled from the specific parsing implementation.
            core.Parts.AddRange(result.Parts); // This allows other methods (like display and nesting) to work with the newly loaded parts.

            // Step3: Update UI based on LoadResult
            labelPath.Text = "Path: ";
            txtPath.Text = fbd.SelectedPath;
            
            lstDwgs.DataSource = null;
            lstDwgs.DataSource = core.Parts.Select(p => p.FileName).ToList();
            lstDwgs.DisplayMember = nameof(Part.FileName);
            
            labelInfo.Text =
                $"Files: {result.FilesFound} | OK: {result.FilesParsedOk} | Errors: {result.FilesWithErrors}\n" +
                $"Parts loaded: {result.PartsLoaded}\n" +
                $"Skipped entities: {result.EntitiesSkipped}";
            
            // button states
            bool hasPart = core.Parts.Count > 0;
            btnNestParts.Enabled = hasPart;
            btnNestParts.Visible = hasPart;
            btnPrevious.Enabled = core.Parts.Count > 1;
            btnPrevious.Visible = hasPart;
            btnNext.Enabled = core.Parts.Count > 1;
            btnNext.Visible = hasPart;

            // Step4: initial display logic. Show first part if exists, otherwise clear picturebox.
            if (hasPart)
            {
                ui.currentDrawingIndex = Math.Clamp(ui.currentDrawingIndex, 0, core.Parts.Count - 1); //this line makes sure the index is within bounds
                DisplaySinglePart(core.Parts[ui.currentDrawingIndex], pictureBox1);
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void btnQueue_Click(object sender, EventArgs e)
        {
            // Step1: get queue info from QueueForm and build query parameters (later: this will be a direct SQL query instead of folder-based)
            using var queueForm = new QueueForm(); // CutNest.WinFormsUI.QueueForm
            if (queueForm.ShowDialog() != DialogResult.OK) // if cancel
            {
                txtPath.Text = "No queue parameters provided.";
                lstDwgs.DataSource = null;
                labelInfo.Text = "No queue parameters provided.";
                return;
            }

            var fabric = queueForm.Fabric;
            var color = queueForm.Color;
            var amount = queueForm.Amount;

            var o2Paths = GetQueue.ByFabricAndColor(fabric, color, amount).ToArray(); // query the database to return a list of O2* files for the criteria.
            if (o2Paths.Length == 0)
            {
                txtPath.Text = $"No queued parts/O2* files found for Fabric: {fabric}, Color: {color}, Amount: {amount}";
                lstDwgs.DataSource = null;
                labelInfo.Text = txtPath.Text;
                return;
            }

            // Step2: Translate queued O2* files -> cache DXF paths
            var translator = new QueuePartTranslator(queueRootPath:    RootPaths.OFF_PART_ROOT,
                                                     dxfCachePath:     RootPaths.OFF_PART_DXF_CACHE,
                                                     searchSubfolders: true);
            var translationResults = translator.TranslateQueuedO2FilesToDxfCache(o2Paths);

            if (!translationResults.Any(r => r.TranslationSucceeded && File.Exists(r.OutputDxfPath))) // If there are no successfully translated DXF files that actually exist, show an error and stop
            {
                txtPath.Text = $"Translation failed for all queued O2* files (cache: {RootPaths.OFF_PART_DXF_CACHE}).";
                lstDwgs.DataSource = null;
                labelInfo.Text = txtPath.Text;
                return;
            }

            // Step3: Load and parse each DXF file
            core.ResetCoreState(); // UI should call this before applying new load
            ui.ResetUiState();
            LoadResult result = LoadFiles( // Core logic moved to CutNest.Core.Load.LoadFiles for better separation of UI logic and Core logic
                translationResults
                    .Where(r => r.TranslationSucceeded && File.Exists(r.OutputDxfPath)) //only keep successful DXFs
                    .Select(r => r.OutputDxfPath)
                    .ToArray(), // keept as array for future extension to multiple folders. Same as [dxfCachePath]
                parsePart: ParsePart); // Pass the ParsePart method as a delegate to be called for each DXF file found. This keeps the loading logic flexible and decoupled from the specific parsing implementation.
            core.Parts.AddRange(result.Parts);

            // Step4: Clear previous data & UI updated feedback
            labelPath.Text = "Queue SQL:";
            txtPath.Text = $"Fabric={fabric} | Color={color} | Path: {RootPaths.OFF_PART_ROOT}";
            lstDwgs.DataSource = null;
            lstDwgs.DataSource = core.Parts.Select(p => p.FileName).ToList();
            lstDwgs.DisplayMember = nameof(Part.FileName);

            labelInfo.Text =
                $"Files: {result.FilesFound} " +
                $"| OK: {result.FilesParsedOk} " +
                $"| Errors: {result.FilesWithErrors}\n" +
                $"Parts loaded: {result.PartsLoaded}\n" +
                $"Skipped entities: {result.EntitiesSkipped}\n" +
                $"Queued O2* files: {translationResults.Count} " +
                $"| Translated DXFs: {translationResults.Count(r => r.TranslationSucceeded)} " +
                $"| Translation failures: {translationResults.Count(r => !r.TranslationSucceeded)}";

            //button states
            bool hasPart = core.Parts.Count > 0;
            btnNestParts.Enabled = hasPart;
            btnNestParts.Visible = hasPart;
            btnPrevious.Enabled = core.Parts.Count > 1;
            btnPrevious.Visible = hasPart;
            btnNext.Enabled = core.Parts.Count > 1;
            btnNext.Visible = hasPart;

            // Step5: initial display logic. Show first part if exists, otherwise clear picturebox.
            if (hasPart)
            {
                ui.currentDrawingIndex = Math.Clamp(ui.currentDrawingIndex, 0, core.Parts.Count - 1); //this line makes sure the index is within bounds
                DisplaySinglePart(core.Parts[ui.currentDrawingIndex], pictureBox1);
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (core.Parts.Count == 0) return;
            ui.showingNestResult = false;
            ui.currentDrawingIndex = (ui.currentDrawingIndex - 1 + core.Parts.Count) % core.Parts.Count;
            lstDwgs.SelectedIndex = ui.currentDrawingIndex;
            DisplaySinglePart(core.Parts[ui.currentDrawingIndex], pictureBox1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (core.Parts.Count == 0) return;
            ui.showingNestResult = false;
            ui.currentDrawingIndex = (ui.currentDrawingIndex + 1) % core.Parts.Count;
            lstDwgs.SelectedIndex = ui.currentDrawingIndex;
            DisplaySinglePart(core.Parts[ui.currentDrawingIndex], pictureBox1);
        }

        public void lstDwgs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDwgs.SelectedIndex >= 0 && lstDwgs.SelectedIndex < core.Parts.Count)
            {
                ui.showingNestResult = false;
                ui.currentDrawingIndex = lstDwgs.SelectedIndex;
                DisplaySinglePart(core.Parts[ui.currentDrawingIndex], pictureBox1);
            }
        }

        private void btnViewNest_Click(object sender, EventArgs e)
        {
            if (core.TopNestResult != null)
            {
                ui.showingNestResult = true;
                DisplayNestResult(core.TopNestResult, pictureBox1);
            }
            else
            {
                labelInfo.Text = "No nesting result available to display. \nPlease run nesting first.";
            }
        }

        private async void btnNestParts_Click(object sender, EventArgs e)
        {
            // 1) Preliminary checks or guard clauses
            if (core.Parts.Count == 0) { MessageBox.Show("No parts loaded."); return; }
            if (ui.nestingDone == true) { MessageBox.Show("Nesting completed or already in progress."); return; }

            // 2) Ask user for settings and build NestingSettings from form inputs
            using var nestingForm = new NestingSettingsForm();
            if (nestingForm.ShowDialog() != DialogResult.OK) return;

            NestingManager.Settings.SheetWidth = nestingForm.SheetWidth;
            NestingManager.Settings.SheetHeight = nestingForm.SheetHeight;
            NestingManager.Settings.Spacing = nestingForm.Spacing;
            NestingManager.Settings.Iterations = nestingForm.Iterations;
            NestingManager.Settings.AllowRotation = nestingForm.AllowRotation;
            NestingManager.Settings.AllowFlipping = nestingForm.AllowFlipping;

            btnNestParts.Enabled = false;
            btnExport.Visible = false;
            btnViewNest.Visible = false;
            this.UseWaitCursor = true;

            try // 4) Prepare settings + fresh context
            {
                NestingManager.RegenerateContext(NestingManager.Settings, _prompter);

                if (NestingManager.Context == null) { MessageBox.Show("Failed to initialize nesting context."); return; }

                // 5) Run nesting asynchronously
                Dbg.Log("Running nesting...");
                var result = await RunNestingAsync(core.Parts, NestingManager.Settings)/*.ConfigureAwait(false)*/;

                if (result == null || result.UsedSheets.Count == 0)
                {
                    Dbg.Log("No nesting result produced.");
                    ui.nestingDone = false;
                    return;
                }

                // 6) Success -> show results
                MessageBox.Show("Nesting Done");
                core.TopNestResult = result;
                ui.showingNestResult = true;
                ui.currentDrawingIndex = 0;

                DisplayNestResult(core.TopNestResult, pictureBox1);

                ui.nestingDone = true;
                btnExport.Visible = true;
                btnViewNest.Visible = true;
                Dbg.Log($"Nesting completed successfully. {result.TotalPartsCount} parts placed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during nesting:\n{ex.Message}",
                    "Nesting Error", MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                Dbg.Log($"Nesting failed: {ex.Message}");
                ui.nestingDone = false;
            }
            finally
            {
                this.UseWaitCursor = false;
                btnNestParts.Enabled = true;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!ui.nestingDone) // nestingDone == false
            {
                MessageBox.Show("Nesting has not been completed. Please complete nesting before exporting.", "Nesting Incomplete", MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                labelInfo.Text = "Export failed: Nesting not completed.";
                Dbg.Log("Export attempted before nesting completed.");
                return;
            }

            using var exportForm = new ExportFormatForm();
            if (exportForm.ShowDialog() != DialogResult.OK)  // export format dialog canceled
            {
                labelInfo.Text = "Export canceled by user.";
                Dbg.Log("Export canceled by user.");
                return;
            }


            if (NestingManager.Context!.State.TopNestResults.Top is not NestResult nestResult 
                || nestResult.UsedSheets.Count == 0)
            {
                labelInfo!.Text = "No nesting result found. Cannot export.";
                return;
            }

            if (exportForm.ExportToDxf)
            {
                using var sfd = new SaveFileDialog
                {
                    Filter = "DXF Files (*.dxf)|*.dxf|All Files (*.*)|*.*",
                    Title = "Export Parts to DXF",
                    AddExtension = true,
                    DefaultExt = "dxf",
                    FileName = "NestedPartsOutput.dxf"
                };
                if (sfd.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(sfd.FileName)) // save folder dialog canceled or
                {
                    labelInfo.Text = "Export canceled or invalid file name.";
                    Dbg.Log("Export to DXF canceled or invalid file name.");
                    return;
                }
                try
                {
                    ExportToDxf(nestResult, sfd.FileName);
                    MessageBox.Show("Export to DXF completed");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred during DXF export:\n{ex.Message}",
                        "Export Error", MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Error);
                    Dbg.Log($"Export to DXF failed: {ex.Message}");
                }
            }

            if (exportForm.ExportToPmac)
            {
                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PMAC Files (*.pmac)|*.pmac",
                    Title = "nested_output.pmac",
                    AddExtension = true,
                    DefaultExt = "pmac",
                    FileName = "NestedPartsOutput.pmac",
                };
                if (sfd.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(sfd.FileName))
                {
                    labelInfo.Text = "Export canceled or invalid file name.";
                    Dbg.Log("Export to PMAC canceled or invalid file name.");
                    return;
                }
                try
                {
                    ExportToPmac(nestResult, sfd.FileName);
                    MessageBox.Show("Export to PMAC completed");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred during PMAC export:\n{ex.Message}",
                        "Export Error", MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Error);
                    Dbg.Log($"Export to PMAC failed: {ex.Message}");
                }
            }
        }
    }
}
