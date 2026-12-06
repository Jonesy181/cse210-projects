public class TraceFossil : Fossil
{
    private string _traceType;
    private string _possibleMaker;

    public TraceFossil(string id, string name, string geologicalPeriod, DateTime discoveryDate, string notes,
        DiscoverySite discoverySite, string traceType, string possibleMaker)
        : base(id, name, geologicalPeriod, discoveryDate, notes, discoverySite)
    {
        _traceType = traceType;
        _possibleMaker = possibleMaker;
    }

    public void UpdateFeatures(string traceType, string possibleMaker)
    {
        _traceType = traceType;
        _possibleMaker = possibleMaker;
    }

    public override string GetDescription()
    {
        return GetBasicDescription() + "\n" +
               $"Trace type: {_traceType}\n" +
               $"Possible maker: {_possibleMaker}";
    }
}