public class CollectionStorage
{
    private readonly string _filePath;

    public CollectionStorage(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(FossilCollection collection)
    {
        using BinaryWriter writer =
            new BinaryWriter(File.Create(_filePath));

        foreach (Fossil fossil in collection.GetAllFossils())
        {
            writer.Write(fossil.GetType().Name);
            writer.Write(fossil.GetId());
            writer.Write(fossil.GetName());
            writer.Write(fossil.GetGeologicalPeriod());
            writer.Write(fossil.GetDiscoveryDate().Ticks);
            writer.Write(fossil.GetNotes());

            DiscoverySite site = fossil.GetDiscoverySite();

            writer.Write(site.GetSiteName());
            writer.Write(site.GetLocation());
            writer.Write(site.GetGeologicalFormation());

            switch (fossil)
            {
                case VertebrateFossil vertebrate:
                    writer.Write(vertebrate.GetSkeletalElement());
                    writer.Write(vertebrate.GetAnimalGroup());
                    break;

                case InvertebrateFossil invertebrate:
                    writer.Write(invertebrate.GetOrganismGroup());
                    writer.Write(invertebrate.GetPreservedStructure());
                    break;

                case PlantFossil plant:
                    writer.Write(plant.GetPlantGroup());
                    writer.Write(plant.GetPlantPart());
                    break;

                case TraceFossil trace:
                    writer.Write(trace.GetTraceType());
                    writer.Write(trace.GetPossibleMaker());
                    break;

                default:
                    throw new InvalidDataException("Unknown fossil type.");
            }
        }
    }

    public FossilCollection Load()
    {
        FossilCollection collection = new FossilCollection();

        if (!File.Exists(_filePath))
        {
            return collection;
        }

        using BinaryReader reader =new BinaryReader(File.OpenRead(_filePath));

        while (reader.BaseStream.Position < reader.BaseStream.Length)
        {
            string type = reader.ReadString();
            string id = reader.ReadString();
            string name = reader.ReadString();
            string period = reader.ReadString();
            DateTime date = new DateTime(reader.ReadInt64());
            string notes = reader.ReadString();

            DiscoverySite site = new DiscoverySite(
                reader.ReadString(),
                reader.ReadString(),
                reader.ReadString());

            string featureOne = reader.ReadString();
            string featureTwo = reader.ReadString();

            Fossil fossil = type switch
            {
                "VertebrateFossil" => new VertebrateFossil(
                    id, name, period, date, notes, site,
                    featureOne, featureTwo),

                "InvertebrateFossil" => new InvertebrateFossil(
                    id, name, period, date, notes, site,
                    featureOne, featureTwo),

                "PlantFossil" => new PlantFossil(
                    id, name, period, date, notes, site,
                    featureOne, featureTwo),

                "TraceFossil" => new TraceFossil(
                    id, name, period, date, notes, site,
                    featureOne, featureTwo),

                _ => throw new InvalidDataException("Unknown fossil type.")
            };

            if (!collection.AddFossil(fossil))
            {
                throw new InvalidDataException("Duplicate fossil ID.");
            }
        }

        return collection;
    }
}