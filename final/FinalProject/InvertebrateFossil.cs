public class InvertebrateFossil : Fossil
{
    private string _organismGroup;
    private string _preservedStructure;

    public InvertebrateFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string organismGroup, string preservedStructure)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _organismGroup = organismGroup;
        _preservedStructure = preservedStructure;
    }

    public void UpdateFeatures(string organismGroup, string preservedStructure)
    {
        _organismGroup = organismGroup;
        _preservedStructure = preservedStructure;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               $"Organism group: {_organismGroup}\n" +
               $"Preserved structure: {_preservedStructure}";
    }
}