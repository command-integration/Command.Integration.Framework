using BenchmarkDotNet.Running;
using Command.Integration.Framework.Benchmarks;

var summary = BenchmarkRunner.Run<PhoneCallPerformanceBenchmarks>();