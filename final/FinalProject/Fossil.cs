public abstract class Fossil
{
    private string _id;
    private string _name;
    private string _geologicalPeriod;
    private DateTime _discoveryDate;
    private string _notes;
    private DiscoverySite _discoverySite;

    protected Fossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes, DiscoverySite discoverySite)
    {
        _id = id;
        _name = name;
        _geologicalPeriod = geologicalPeriod;
        _discoveryDate = discoveryDate;
        _notes = notes;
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

    public void UpdateDetails(string name, string period, DateTime date, string notes)
    {
        _name = name;
        _geologicalPeriod = period;
        _discoveryDate = date;
        _notes = notes;
    }

    public void SetDiscoverySite(DiscoverySite site)
    {
        _discoverySite = site;
    }

    public string GetBasicDescription()
    {
        return $"ID: {_id}\n" +
               $"Name: {_name}\n" +
               $"Period: {_geologicalPeriod}\n" +
               $"Discovered: {_discoveryDate:yyyy-MM-dd}\n" +
               $"Notes: {_notes}\n" +
               $"Discovery site: {_discoverySite.GetDescription()}";
    }

    public abstract string GetDescription();
}