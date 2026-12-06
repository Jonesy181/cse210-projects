using System;

public class Program
{
    private FossilCollection _collection;
    private SpecimenLabel _labelFormatter;

    public Program()
    {
        _collection = new FossilCollection();
        _labelFormatter = new SpecimenLabel();
    }

    public static void Main()
    {
        Program program = new Program();
        program.Run();
    }

    private void Run()
    {
        Console.WriteLine("FOSSIL COLLECTION MANAGER");
        Console.WriteLine("Simple demonstration\n");

        AddSampleFossils();
        ViewCollection();
        GenerateLabel();
    }

    private void AddSampleFossils()
    {
        // Fictional records for demonstrating the program.
        DiscoverySite site = new DiscoverySite(
            "Sample Dig Site",
            "Example Location",
            "Unknown");

        VertebrateFossil tooth = new VertebrateFossil(
            "F001",
            "Dinosaur Tooth",
            "Jurassic",
            DateTime.Today,
            "Small tooth fragment.",
            site,
            "Tooth",
            "Dinosaur");

        InvertebrateFossil ammonite = new InvertebrateFossil(
            "F002",
            "Ammonite",
            "Jurassic",
            DateTime.Today,
            "Coiled shell specimen.",
            site,
            "Ammonite",
            "Shell");

        PlantFossil fern = new PlantFossil(
            "F003",
            "Fern Impression",
            "Jurassic",
            DateTime.Today,
            "Leaf impression in rock.",
            site,
            "Fern",
            "Leaf");

        TraceFossil footprint = new TraceFossil(
            "F004",
            "Dinosaur Track",
            "Jurassic",
            DateTime.Today,
            "Three-toed footprint.",
            site,
            "Footprint",
            "Unknown dinosaur");

        _collection.AddFossil(tooth);
        _collection.AddFossil(ammonite);
        _collection.AddFossil(fern);
        _collection.AddFossil(footprint);
    }

    private void ViewCollection()
    {
        Console.WriteLine("--- COLLECTION ---\n");

        foreach (Fossil fossil in _collection.GetAllFossils())
        {
            Console.WriteLine(fossil.GetDescription());
            Console.WriteLine();
        }
    }

    private void GenerateLabel()
    {
        if (_collection.GetAllFossils().Count > 0)
        {
            Fossil firstFossil = _collection.GetAllFossils()[0];

            string label = _labelFormatter.GenerateLabel(firstFossil);

            Console.WriteLine("--- EXAMPLE LABEL ---\n");
            Console.WriteLine(label);
        }
    }
}