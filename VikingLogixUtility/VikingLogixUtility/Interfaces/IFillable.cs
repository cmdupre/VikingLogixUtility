using VikingLogixUtility.Models;

namespace VikingLogixUtility.Interfaces
{
    internal interface IFillable
    {
        bool IsRunning { get; }
        TagEditorGridTable TagEditorGridTable { get; }
        void FillColumn();
    }
}
