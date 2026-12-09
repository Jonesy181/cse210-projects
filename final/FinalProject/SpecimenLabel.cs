public class SpecimenLabel
{
    public string GenerateLabel(Fossil fossil)
    {
        if (fossil == null)
        {
            throw new ArgumentNullException(nameof(fossil));
        }

        return "================================\n" +
               "         SPECIMEN LABEL\n" +
               "================================\n" +
               fossil.GetDescription() + "\n" +
               "================================";
    }
}