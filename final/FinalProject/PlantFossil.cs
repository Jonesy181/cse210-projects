public class PlantFossil : Fossil
{
    private string _plantGroup;
    private string _plantPart;

    public PlantFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string plantGroup, string plantPart)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _plantGroup = ValidateRequiredText(plantGroup, nameof(plantGroup));
        _plantPart = ValidateRequiredText(plantPart, nameof(plantPart));
    }

    public string GetPlantGroup()
    {
        return _plantGroup;
    }

    public string GetPlantPart()
    {
        return _plantPart;
    }

    public void UpdateFeatures(string plantGroup, string plantPart)
    {
        string validatedGroup = ValidateRequiredText(plantGroup, nameof(plantGroup));
        string validatedPart = ValidateRequiredText(plantPart, nameof(plantPart));

        _plantGroup = validatedGroup;
        _plantPart = validatedPart;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               "Fossil type: Plant\n" +
               $"Plant group: {_plantGroup}\n" +
               $"Plant part: {_plantPart}";
    }
}