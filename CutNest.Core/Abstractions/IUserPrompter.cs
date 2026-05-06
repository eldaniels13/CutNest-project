using DeepNestLib;

namespace CutNest.Core.Abstractions
{
    public interface IUserPrompter
    {
        void Info(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Information);
        bool OkCancel(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Question);
        DeepNestLib.MessageBoxResult YesNoCancel(string caption, string text, DeepNestLib.MessageBoxIcon icon = DeepNestLib.MessageBoxIcon.Question);
    }
}