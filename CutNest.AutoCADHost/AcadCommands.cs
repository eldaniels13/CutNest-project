using Autodesk.AutoCAD.Runtime;
using CutNest.WinFormsUI;

namespace CutNest.AutoCADHost
{
    // this file defines the AutoCAD command to launch the CutNestForm UI when the project is loaded via NETLOAD
    // the same UI is also used by the standalone EXE launcher project CutNest_Launcher
    // this file should only contain NO business logic, any processing, geometry, or nesting logic must live elsewhere
    public class CutNestCommands
    {
        [CommandMethod("CutNest")] // CW = Cut Window
        public void ShowCutNest()
        {
            Autodesk.AutoCAD.ApplicationServices.Application.ShowModelessDialog(new CutNestForm()); // modeless = non-blocking; modal = blocking AutoCAD UI

            // when creating CutNest.WinFormsUI, AutoCADHost references that instead.

        } // currently opens a new instance each run; if state added, consider single-instance behavior to avoid duplicate UIs
    }
}