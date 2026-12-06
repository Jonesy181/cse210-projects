public class CollectionStorage
{
    private string _filePath;

    public CollectionStorage(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(FossilCollection collection)
    {
        throw new NotImplementedException(
            $"Saving to '{_filePath}' is not implemented yet.");
    }

    public FossilCollection Load()
    {
        throw new NotImplementedException(
            $"Loading from '{_filePath}' is not implemented yet.");
    }
}