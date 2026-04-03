// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Disable test parallelization to prevent multiple DCP/dotnet processes from running
// concurrently and exhausting CPU on resource-constrained CI runners. See #15832.
[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly, DisableTestParallelization = true, MaxParallelThreads = 1)]
