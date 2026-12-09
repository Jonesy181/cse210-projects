public class TraceFossil : Fossil
{
    private string _traceType;
    private string _possibleMaker;

    public TraceFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string traceType, string possibleMaker)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _traceType = ValidateRequiredText(traceType, nameof(traceType));
        _possibleMaker = ValidateRequiredText(possibleMaker, nameof(possibleMaker));
    }

    public string GetTraceType()
    {
        return _traceType;
    }

    public string GetPossibleMaker()
    {
        return _possibleMaker;
    }

    public void UpdateFeatures(string traceType, string possibleMaker)
    {
        string validatedType = ValidateRequiredText(traceType, nameof(traceType));
        string validatedMaker = ValidateRequiredText(possibleMaker, nameof(possibleMaker));

        _traceType = validatedType;
        _possibleMaker = validatedMaker;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               "Fossil type: Trace\n" +
               $"Trace type: {_traceType}\n" +
               $"Possible maker: {_possibleMaker}";
    }
}