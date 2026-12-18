using GMForce.Bricks.Initialization.Filters;
using GMForce.Bricks.Tests.Initialization.Filters.Sources;

namespace GMForce.Bricks.Tests.Initialization.Filters;

internal sealed class RollbackTransactionFilterFixture
{
    [TestCaseSource(typeof(ModelStateSource), nameof(ModelStateSource.Cases))]
    public void CancelSavingBeforeInvalidAction(ModelStateData row)
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var context = new ActionExecutingContextBuilder().WithModelState(row.Valid).Build();

        new RollbackTransactionFilter(() => unitOfWork).OnActionExecuting(context);

        A.CallTo(() => unitOfWork.CancelSaving()).MustHaveHappened(row.ExpectedCancellations, Times.Exactly);
    }

    [TestCaseSource(typeof(ModelStateSource), nameof(ModelStateSource.Cases))]
    public void CancelSavingAfterInvalidAction(ModelStateData row)
    {
        var unitOfWork = A.Fake<IUnitOfWork>();
        var context = new ActionExecutedContextBuilder().WithModelState(row.Valid).Build();

        new RollbackTransactionFilter(() => unitOfWork).OnActionExecuted(context);

        A.CallTo(() => unitOfWork.CancelSaving()).MustHaveHappened(row.ExpectedCancellations, Times.Exactly);
    }
}
