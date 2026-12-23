using System.Diagnostics;
using CSharpAdvancedAlgorithms;

Console.WriteLine("=== Entrenamiento de Algoritmia Avanzada en C# (.NET 11) ===
");

var sw = Stopwatch.StartNew();
DijkstraConstrained.RunDemo();
BoundedMemoryLcs.RunDemo();
ZeroAllocStrings.RunDemo();
IterativeSegmentTree.RunDemo();
BitmaskAssignment.RunDemo();
sw.Stop();

Console.WriteLine($"Ejecución completa en {sw.Elapsed.TotalMilliseconds:F3} ms");
