using Xunit;

namespace DapperLibrary.Extensions.Archive.Tests;

/// <summary>
/// Every suite here creates a real context, and creating one registers it with the process-wide
/// <c>DapperContextFactory.Instance</c>. Running those suites in parallel makes them walk that
/// shared list while another suite is adding to it, so they are serialised.
/// </summary>
[CollectionDefinition("Non-Parallel Collection", DisableParallelization = true)]
public class NonParallelCollectionDefinitionClass;
