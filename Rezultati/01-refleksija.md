```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.5909/23H2/2023Update/SunValley3)
AMD Ryzen 7 7730U with Radeon Graphics 2.00GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.402
  [Host]     : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3


```
| Method    | Mean     | Error    | StdDev   | Ratio | RatioSD | Gen0      | Gen1      | Gen2     | Allocated | Alloc Ratio |
|---------- |---------:|---------:|---------:|------:|--------:|----------:|----------:|---------:|----------:|------------:|
| Map       | 70.34 ms | 1.394 ms | 1.235 ms |  1.00 |    0.02 | 3428.5714 | 1142.8571 | 285.7143 |  26.71 MB |        1.00 |
| MapCached | 49.51 ms | 0.953 ms | 1.135 ms |  0.70 |    0.02 | 2600.0000 | 1100.0000 | 300.0000 |  19.07 MB |        0.71 |
