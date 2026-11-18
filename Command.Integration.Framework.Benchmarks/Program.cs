using BenchmarkDotNet.Running;
using Command.Integration.Framework.Benchmarks;

BenchmarkSwitcher
    .FromAssembly(typeof(Program).Assembly)
    .Run(args);
