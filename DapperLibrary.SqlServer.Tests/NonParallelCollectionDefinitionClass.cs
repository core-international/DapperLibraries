using Xunit;

namespace DapperLibrary.SqlServer.Tests;

[CollectionDefinition("Non-Parallel Collection", DisableParallelization = true)]
public class NonParallelCollectionDefinitionClass;