using GMForce.Bricks.Initialization.Filters;
using GMForce.Bricks.Tests.Initialization.Filters.Sources;

namespace GMForce.Bricks.Tests.Initialization.Filters;

internal sealed class RollbackTransactionFilterFixture
{
    [TestCaseSource(typeof(ModelStateSource), nameof(ModelStateSource.Cases))]
    public void CancelSavingBeforeInvalidAction(ModelStateData row)
    {
        var unitOfWork = new RecordingUnitOfWork();
        var context = new ActionExecutingContextBuilder().WithModelState(row.Valid).Build();

        new RollbackTransactionFilter(() => unitOfWork).OnActionExecuting(context);

        unitOfWork.SavingCancelled.ShouldEqual(row.ExpectedCancelled);
    }

    [TestCaseSource(typeof(ModelStateSource), nameof(ModelStateSource.Cases))]
    public void CancelSavingAfterInvalidAction(ModelStateData row)
    {
        var unitOfWork = new RecordingUnitOfWork();
        var context = new ActionExecutedContextBuilder().WithModelState(row.Valid).Build();

        new RollbackTransactionFilter(() => unitOfWork).OnActionExecuted(context);

        unitOfWork.SavingCancelled.ShouldEqual(row.ExpectedCancelled);
    }
}
