using Xunit;

// The synchronous DapperContext operations wait for asynchronous code that resumes on xUnit's context, which has one
// thread per core: run in parallel, these tests block every thread of a small CI machine and never finish.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
