// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// When DISABLE_TEST_PARALLELIZATION is defined (via /p:DisableTestParallelization=true on the
// command line), disable xUnit parallel execution to prevent concurrent DCP processes from
// exhausting CPU on resource-constrained CI runners. See #15832.
#if DISABLE_TEST_PARALLELIZATION
[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly, DisableTestParallelization = true, MaxParallelThreads = 1)]
#else
[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly)]
#endif
