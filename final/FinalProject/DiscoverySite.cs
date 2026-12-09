public class DiscoverySite
{
    private string _siteName;
    private string _location;
    private string _geologicalFormation;

    public DiscoverySite(string siteName, string location, string geologicalFormation)
    {
        _siteName = ValidateRequiredText(siteName, nameof(siteName));
        _location = ValidateRequiredText(location, nameof(location));
        _geologicalFormation = ValidateRequiredText(geologicalFormation, nameof(geologicalFormation));
    }

    public string GetSiteName()
    {
        return _siteName;
    }

    public string GetLocation()
    {
        return _location;
    }

    public string GetGeologicalFormation()
    {
        return _geologicalFormation;
    }

    public void UpdateSite(string siteName, string location, string formation)
    {
        string validatedName = ValidateRequiredText(siteName, nameof(siteName));
        string validatedLocation = ValidateRequiredText(location, nameof(location));
        string validatedFormation = ValidateRequiredText(formation, nameof(formation));

        _siteName = validatedName;
        _location = validatedLocation;
        _geologicalFormation = validatedFormation;
    }

    public string GetDescription()
    {
        return $"{_siteName}, {_location}\n" +
               $"Formation: {_geologicalFormation}";
    }

    private static string ValidateRequiredText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Enter a value or use 'Unknown'.", parameterName);
        }

        return value.Trim();
    }
}