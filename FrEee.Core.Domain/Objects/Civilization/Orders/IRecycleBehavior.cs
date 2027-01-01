using System.Collections.Generic;
using FrEee.Objects.LogMessages;
using FrEee.Objects.Space;

namespace FrEee.Objects.Civilization.Orders;

/// <summary>
/// A type of recycle behavior (scrap, analyze, etc.)
/// </summary>
public interface IRecycleBehavior
{
    string Verb { get; }

    void Execute(IRecyclable target, bool didRecycle = false);

    IEnumerable<LogMessage> GetErrors(IMobileSpaceObject executor, IRecyclable target);
}