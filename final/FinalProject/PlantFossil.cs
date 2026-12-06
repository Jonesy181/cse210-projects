public class PlantFossil : Fossil
{
    private string _plantGroup;
    private string _plantPart;

    public PlantFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string plantGroup, string plantPart)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _plantGroup = plantGroup;
        _plantPart = plantPart;
    }

    public void UpdateFeatures(string plantGroup, string plantPart)
    {
        _plantGroup = plantGroup;
        _plantPart = plantPart;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               $"Plant group: {_plantGroup}\n" +
               $"Plant part: {_plantPart}";
    }
}