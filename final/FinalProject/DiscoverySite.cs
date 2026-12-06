public class DiscoverySite
{
    private string _siteName;
    private string _location;
    private string _geologicalFormation;

    public DiscoverySite(string siteName, string location, string geologicalFormation)
    {
        _siteName = siteName;
        _location = location;
        _geologicalFormation = geologicalFormation;
    }

    public void UpdateSite(string siteName, string location, string formation)
    {
        _siteName = siteName;
        _location = location;
        _geologicalFormation = formation;
    }

    public string GetDescription()
    {
        return $"{_siteName}, {_location}\n" +
               $"Formation: {_geologicalFormation}";
    }
}