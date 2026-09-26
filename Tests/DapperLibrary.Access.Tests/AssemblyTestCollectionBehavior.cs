using Xunit;

// Contexts register with the process-wide DapperContextFactory.Instance and share process-wide
// schema caches, and Use() swaps the factory's context creator, so suites here must not interleave.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
