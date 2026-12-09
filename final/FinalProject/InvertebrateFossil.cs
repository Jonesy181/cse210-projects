public class InvertebrateFossil : Fossil
{
    private string _organismGroup;
    private string _preservedStructure;

    public InvertebrateFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string organismGroup, string preservedStructure)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _organismGroup = ValidateRequiredText(organismGroup, nameof(organismGroup));
        _preservedStructure = ValidateRequiredText(preservedStructure, nameof(preservedStructure));
    }

    public string GetOrganismGroup()
    {
        return _organismGroup;
    }

    public string GetPreservedStructure()
    {
        return _preservedStructure;
    }

    public void UpdateFeatures(string organismGroup, string preservedStructure)
    {
        string validatedGroup = ValidateRequiredText(organismGroup, nameof(organismGroup));
        string validatedStructure = ValidateRequiredText(preservedStructure, nameof(preservedStructure));

        _organismGroup = validatedGroup;
        _preservedStructure = validatedStructure;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               "Fossil type: Invertebrate\n" +
               $"Organism group: {_organismGroup}\n" +
               $"Preserved structure: {_preservedStructure}";
    }
}