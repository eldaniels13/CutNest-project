using CutNest.Core.Abstractions;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Application = Autodesk.AutoCAD.ApplicationServices.Application;

namespace CutNest.AutoCADHost
{
    public sealed class AutoCadPrompter : IUserPrompter
    {
        public void Info(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Information)
        {
            var ed = Application.DocumentManager.MdiActiveDocument.Editor; // modified
            ed.WriteMessage($"\n[{caption}] {text}"); // modified
        }

        public bool OkCancel(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Question)
        {
            var ed = Application.DocumentManager.MdiActiveDocument.Editor; // modified
            var opts = new PromptKeywordOptions($"\n[{caption}] {text}"); // modified
            opts.Keywords.Add("OK"); // modified
            opts.Keywords.Add("Cancel"); // modified
            opts.AllowNone = true; // modified

            var res = ed.GetKeywords(opts); // modified
            return res.Status == PromptStatus.OK && res.StringResult == "OK"; // modified
        }

        public DeepNestLib.MessageBoxResult YesNoCancel(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Question)
        {
            var ed = Application.DocumentManager.MdiActiveDocument.Editor; // modified
            var opts = new PromptKeywordOptions($"\n[{caption}] {text}"); // modified
            opts.Keywords.Add("Yes"); // modified
            opts.Keywords.Add("No"); // modified
            opts.Keywords.Add("Cancel"); // modified
            opts.AllowNone = true; // modified

            var res = ed.GetKeywords(opts); // modified
            if (res.Status != PromptStatus.OK) return DeepNestLib.MessageBoxResult.Cancel; // modified

            return res.StringResult switch // modified
            {
                "Yes" => DeepNestLib.MessageBoxResult.Yes,
                "No" => DeepNestLib.MessageBoxResult.No,
                _ => DeepNestLib.MessageBoxResult.Cancel
            };
        }
    }
}