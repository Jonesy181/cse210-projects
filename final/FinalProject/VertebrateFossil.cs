public class VertebrateFossil : Fossil
{
    private string _skeletalElement;
    private string _animalGroup;

    public VertebrateFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string skeletalElement, string animalGroup)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _skeletalElement = ValidateRequiredText(skeletalElement, nameof(skeletalElement));

        _animalGroup = ValidateRequiredText(animalGroup, nameof(animalGroup));
    }

    public string GetSkeletalElement()
    {
        return _skeletalElement;
    }

    public string GetAnimalGroup()
    {
        return _animalGroup;
    }

    public void UpdateFeatures(string skeletalElement, string animalGroup)
    {
        string validatedElement = ValidateRequiredText(skeletalElement, nameof(skeletalElement));

        string validatedGroup = ValidateRequiredText(animalGroup, nameof(animalGroup));

        _skeletalElement = validatedElement;
        _animalGroup = validatedGroup;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               "Fossil type: Vertebrate\n" +
               $"Skeletal element: {_skeletalElement}\n" +
               $"Animal group: {_animalGroup}";
    }

}