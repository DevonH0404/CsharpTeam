using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using LibraryApp;

namespace LibraryApp.Benchmarks;

[MemoryDiagnoser]
public class LibraryBenchmarks
{
    private Catalog _catalog = null!;

    [GlobalSetup]
    public void Setup()
    {
        _catalog = new Catalog();
        for (int i = 0; i < 1_000; i++)
        {
            _catalog.AddBook(new Book($"Book {i}", "Author", $"ISBN-{i:D4}", 3));
        }
    }

    [Benchmark]
    public void CheckOut1000Times()
    {
        var book = new Book("Perf Test", "Author", "PERF-001", 10_000);
        for (int i = 0; i < 1_000; i++)
        {
            book.CheckOut();
        }
    }

    [Benchmark]
    public void SearchCatalog()
    {
        _catalog.SearchByTitle("Book 5");
    }
}