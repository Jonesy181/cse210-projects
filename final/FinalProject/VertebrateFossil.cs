public class VertebrateFossil : Fossil
{
    private string _skeletalElement;
    private string _animalGroup;

    public VertebrateFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string skeletalElement, string animalGroup)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _skeletalElement = skeletalElement;
        _animalGroup = animalGroup;
    }

    public void UpdateFeatures(string skeletalElement, string animalGroup)
    {
        _skeletalElement = skeletalElement;
        _animalGroup = animalGroup;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               $"Skeletal element: {_skeletalElement}\n" +
               $"Animal group: {_animalGroup}";
    }
}