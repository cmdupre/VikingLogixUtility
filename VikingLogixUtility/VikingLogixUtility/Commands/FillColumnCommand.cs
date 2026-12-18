using VikingLogixUtility.Bases;
using VikingLogixUtility.Interfaces;

namespace VikingLogixUtility.Commands
{
    internal sealed class FillColumnCommand(IFillable viewModel) : BaseCommand
    {
        public override bool CanExecute(object? parameter)
        {
            return !viewModel.IsRunning && viewModel.TagEditorGridTable.VisibleRows.Any();
        }

        public override void Execute(object? parameter)
        {
            viewModel.FillColumn();
        }
    }
}
