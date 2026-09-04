using Xunit;

// Creating a context registers it with the process-wide DapperContextFactory.Instance, and the
// schema caches behind DapperContext are process-wide too. Suites in this assembly that run in
// parallel walk those shared structures while another suite is adding to them, which surfaces as
// "Collection was modified" from inside the library rather than as a failed assertion.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
