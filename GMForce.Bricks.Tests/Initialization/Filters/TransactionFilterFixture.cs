using GMForce.Bricks.Initialization.Filters;
using GMForce.Bricks.Tests.Initialization.Filters.Sources;

namespace GMForce.Bricks.Tests.Initialization.Filters;

internal sealed class TransactionFilterFixture
{
    [TestCaseSource(typeof(ActionResultSource), nameof(ActionResultSource.Cases))]
    public async Task SaveOnlySuccessfulActions(ActionResultData row)
    {
        var unitOfWork = new RecordingUnitOfWork();
        var context = new ActionExecutingContextBuilder().WithModelState(row.ValidModel).Build();

        await new TransactionFilter(() => unitOfWork).OnActionExecutionAsync(context, () => Task.FromResult(row.Executed.Build()));

        unitOfWork.Saves.ShouldEqual(row.ExpectedSaves);
    }
}
