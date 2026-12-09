#nullable enable

public class Menu
{
    private FossilCollection _collection = new FossilCollection();
    private readonly CollectionStorage _storage = new CollectionStorage("fossils.dat");
    private SpecimenLabel _labelFormatter = new SpecimenLabel();

    public void Run()
    {
        Console.WriteLine("FOSSIL COLLECTION MANAGER");
        Console.WriteLine("Choose 8 to load a previous collection.");

        while (true)
        {
            try
            {
                DisplayMenu();

                switch (ReadText("Choose an option: "))
                {
                    case "1":
                        AddFossil();
                        break;

                    case "2":
                        DisplayFossils(_collection.GetAllFossils());
                        break;

                    case "3":
                        SearchCollection();
                        break;

                    case "4":
                        EditFossil();
                        break;

                    case "5":
                        RemoveFossil();
                        break;

                    case "6":
                        GenerateLabel();
                        break;

                    case "7":
                        _storage.Save(_collection);
                        Console.WriteLine("Collection saved.");
                        break;

                    case "8":
                        LoadCollection();
                        break;

                    case "0":
                        if (Confirm("Exit? Unsaved changes will be lost."))
                        {
                            return;
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception exception) when (
                exception is ArgumentException ||
                exception is IOException ||
                exception is UnauthorizedAccessException)
            {
                Console.WriteLine($"Error: {exception.Message}");
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine(
            "\n1. Add fossil\n" +
            "2. View collection\n" +
            "3. Search collection\n" +
            "4. Edit fossil\n" +
            "5. Remove fossil\n" +
            "6. Generate label\n" +
            "7. Save collection\n" +
            "8. Load collection\n" +
            "0. Exit");
    }

    private void AddFossil()
    {
        Fossil fossil = ReadFossil();

        if (_collection.AddFossil(fossil))
        {
            Console.WriteLine("Fossil added. Remember to save.");
        }
        else
        {
            Console.WriteLine("That ID is already in use.");
        }
    }

    private Fossil ReadFossil()
    {
        Console.WriteLine(
            "\n1. Vertebrate\n" +
            "2. Invertebrate\n" +
            "3. Plant\n" +
            "4. Trace");

        string type = ReadText("Fossil type: ");

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            throw new ArgumentException("Invalid fossil type.");
        }

        string id = ReadText("ID: ");
        string name = ReadText("Name: ");
        string period = ReadText("Geological period: ");
        DateTime date = ReadDate();
        string notes = ReadText("Notes (optional): ", false);

        Console.WriteLine("Use 'Unknown' for unidentified details.");

        DiscoverySite site = new DiscoverySite(ReadText("Site name: "), ReadText("Location: "), ReadText("Geological formation: "));

        switch (type)
        {
            case "1":
                return new VertebrateFossil(
                    id, name, period, date, notes, site,
                    ReadText("Skeletal element: "),
                    ReadText("Animal group: "));

            case "2":
                return new InvertebrateFossil(
                    id, name, period, date, notes, site,
                    ReadText("Organism group: "),
                    ReadText("Preserved structure: "));

            case "3":
                return new PlantFossil(
                    id, name, period, date, notes, site,
                    ReadText("Plant group: "),
                    ReadText("Plant part: "));

            default:
                return new TraceFossil(
                    id, name, period, date, notes, site,
                    ReadText("Trace type: "),
                    ReadText("Possible maker: "));
        }
    }

    private void DisplayFossils(IEnumerable<Fossil> fossils)
    {
        int count = 0;

        foreach (Fossil fossil in fossils)
        {
            Console.WriteLine("\n----------------------------");
            Console.WriteLine(fossil.GetDescription());
            count++;
        }

        Console.WriteLine($"\nSpecimens displayed: {count}");
    }

    private void SearchCollection()
    {
        Console.WriteLine("\n1. Name\n2. Period\n3. Fossil type");

        string choice = ReadText("Search by: ");

        if (choice != "1" && choice != "2" && choice != "3")
        {
            Console.WriteLine("Invalid search option.");
            return;
        }

        if (choice == "3")
        {
            Console.WriteLine("Enter Vertebrate, Invertebrate, Plant, or Trace.");
        }

        string text = ReadText("Search text: ");

        switch (choice)
        {
            case "1":
                DisplayFossils(_collection.SearchByName(text));
                break;

            case "2":
                DisplayFossils(_collection.SearchByPeriod(text));
                break;

            case "3":
                DisplayFossils(_collection.SearchByType(text));
                break;
        }
    }

    private void EditFossil()
    {
        Fossil? original = SelectFossil();

        if (original == null)
        {
            return;
        }

        Console.WriteLine("\nCurrent information:");
        Console.WriteLine(original.GetDescription());

        Console.WriteLine("\nEnter the complete replacement information.");

        Fossil replacement = ReadFossil();

        Fossil? existing = _collection.FindById(
            replacement.GetId());

        if (existing != null && !object.ReferenceEquals(existing, original))
        {
            Console.WriteLine("That ID belongs to another specimen.");
            return;
        }

        _collection.RemoveFossil(original.GetId());
        _collection.AddFossil(replacement);

        Console.WriteLine("Fossil updated. Remember to save.");
    }

    private void RemoveFossil()
    {
        Fossil? fossil = SelectFossil();

        if (fossil != null &&
            Confirm($"Remove '{fossil.GetName()}'?"))
        {
            _collection.RemoveFossil(fossil.GetId());

            Console.WriteLine("Fossil removed. Remember to save.");
        }
    }

    private void GenerateLabel()
    {
        Fossil? fossil = SelectFossil();

        if (fossil != null)
        {
            Console.WriteLine(_labelFormatter.GenerateLabel(fossil));
        }
    }

    private void LoadCollection()
    {
        if (!File.Exists("fossils.dat"))
        {
            Console.WriteLine("No saved collection was found.");
            return;
        }

        if (_collection.GetAllFossils().Count > 0 && !Confirm("Replace the current collection with the saved one?"))
        {
            return;
        }

        _collection = _storage.Load();

        Console.WriteLine("Collection loaded.");
    }

    private Fossil? SelectFossil()
    {
        Fossil? fossil = _collection.FindById(
            ReadText("Specimen ID: "));

        if (fossil == null)
        {
            Console.WriteLine("Specimen not found.");
        }

        return fossil;
    }

    private DateTime ReadDate()
    {
        while (true)
        {
            string input = ReadText("Discovery date: ");

            if (DateTime.TryParse(input, out DateTime date))
            {
                return date.Date;
            }

            Console.WriteLine("Enter a valid date.");
        }
    }

    private string ReadText(string prompt, bool required = true)
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new OperationCanceledException();
            }

            input = input.Trim();

            if (!required || input.Length > 0)
            {
                return input;
            }

            Console.WriteLine("A value is required.");
        }
    }

    private bool Confirm(string prompt)
    {
        return string.Equals(
            ReadText(prompt + " (y/n): ", false),
            "y",
            StringComparison.OrdinalIgnoreCase);
    }
}