using Xunit;

namespace DapperLibrary.StatementBuilder.Tests;

/// <summary>
/// The suites that build statements against a real context register that context with the
/// process-wide <c>DapperContextFactory.Instance</c>. Running them in parallel makes them walk that
/// shared list while another suite is adding to it, so they are serialised.
/// </summary>
[CollectionDefinition("Non-Parallel Collection", DisableParallelization = true)]
public class NonParallelCollectionDefinitionClass;
