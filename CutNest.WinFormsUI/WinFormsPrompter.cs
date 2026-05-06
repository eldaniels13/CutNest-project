using CutNest.Core.Abstractions;
using DeepNestLib;
using System.Windows.Forms;
using CutNest.Core;

namespace CutNest.WinFormsUI
{
    // centralized helper for user prompts (e.g., message boxes, dialogs). DeepNest engine needs.
    // In DEBUG it also logs prompts via Dbg.Log(...) for troubleshooting and traceability.
    // Uses DeepNestLib.MessageBoxIcon and maps it to WinForms MessageBoxIcon (best integration pattern
    public sealed class WinFormsPrompter : IUserPrompter
    {
        private static System.Windows.Forms.MessageBoxIcon MapIcon(DeepNestLib.MessageBoxIcon icon) => icon switch
        {
            DeepNestLib.MessageBoxIcon.Information => System.Windows.Forms.MessageBoxIcon.Information,
            DeepNestLib.MessageBoxIcon.Warning => System.Windows.Forms.MessageBoxIcon.Warning,
            DeepNestLib.MessageBoxIcon.Error => System.Windows.Forms.MessageBoxIcon.Error,
            DeepNestLib.MessageBoxIcon.Question => System.Windows.Forms.MessageBoxIcon.Question,
            _ => System.Windows.Forms.MessageBoxIcon.None
        };
        
        public void Info(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Information)
        {
            Dbg.Log($"[Prompt:Info] {caption}: {text}");
            MessageBox.Show(text, caption, MessageBoxButtons.OK, MapIcon(icon));
        }

        public bool OkCancel(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Question)
        {
            Dbg.Log($"[Prompt:OkCancel] {caption}: {text}");
            var result = MessageBox.Show(text, caption, MessageBoxButtons.OKCancel, MapIcon(icon));
            return result == DialogResult.OK;
        }

        public DeepNestLib.MessageBoxResult YesNoCancel(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Question)
        {
            Dbg.Log($"[Prompt:YesNoCancel] {caption}: {text}");
            var result = MessageBox.Show(text, caption, MessageBoxButtons.YesNoCancel, MapIcon(icon));
            return result switch
            {
                DialogResult.Yes => DeepNestLib.MessageBoxResult.Yes,
                DialogResult.No => DeepNestLib.MessageBoxResult.No,
                _ => DeepNestLib.MessageBoxResult.Cancel,
            };
        }
    }
}
