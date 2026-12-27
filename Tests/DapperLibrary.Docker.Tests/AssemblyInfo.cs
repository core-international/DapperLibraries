using Xunit;

// Each test starts a database server: in parallel they load the machine until Docker itself takes too long to answer.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
