public abstract class Fossil
{
    private string _id;
    private string _name;
    private string _geologicalPeriod;
    private DateTime _discoveryDate;
    private string _notes;
    private DiscoverySite _discoverySite;

    protected Fossil(
        string id,
        string name,
        string geologicalPeriod,
        DateTime discoveryDate,
        string notes,
        DiscoverySite discoverySite)
    {
        _id = ValidateRequiredText(id, nameof(id));
        _name = ValidateRequiredText(name, nameof(name));
        _geologicalPeriod = ValidateRequiredText(
            geologicalPeriod, nameof(geologicalPeriod));

        if (discoverySite == null)
        {
            throw new ArgumentNullException(nameof(discoverySite));
        }

        _discoveryDate = discoveryDate.Date;
        _notes = (notes ?? string.Empty).Trim();
        _discoverySite = discoverySite;
    }

    public string GetId()
    {
        return _id;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetGeologicalPeriod()
    {
        return _geologicalPeriod;
    }

    public DateTime GetDiscoveryDate()
    {
        return _discoveryDate;
    }

    public string GetNotes()
    {
        return _notes;
    }

    public DiscoverySite GetDiscoverySite()
    {
        return _discoverySite;
    }

    public void UpdateDetails(
        string name,
        string period,
        DateTime date,
        string notes)
    {
        // Check and validate before changing any existing information.
        string validatedName = ValidateRequiredText(name, nameof(name));
        string validatedPeriod = ValidateRequiredText(period, nameof(period));

        _name = validatedName;
        _geologicalPeriod = validatedPeriod;
        _discoveryDate = date.Date;
        _notes = (notes ?? string.Empty).Trim();
    }

    public void SetDiscoverySite(DiscoverySite site)
    {
        if (site == null)
        {
            throw new ArgumentNullException(nameof(site));
        }

        _discoverySite = site;
    }

    public string GetBasicDescription()
    {
        string displayedNotes = string.IsNullOrWhiteSpace(_notes)
            ? "None"
            : _notes;

        return $"ID: {_id}\n" +
               $"Name: {_name}\n" +
               $"Period: {_geologicalPeriod}\n" +
               $"Discovered: {_discoveryDate:yyyy-MM-dd}\n" +
               $"Notes: {displayedNotes}\n" +
               $"Discovery site: {_discoverySite.GetDescription()}";
    }

    private static string ValidateRequiredText(
        string value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "A value is required.",
                parameterName);
        }

        return value.Trim();
    }

    public abstract string GetDescription();
}