using System.Linq.Expressions;
using System.Reflection;

namespace GMForce.Bricks.Tests.Initialization.Http.Sources;

internal sealed record PropertyNameData(MemberInfo? Member, LambdaExpression? Expression, string Expected);
