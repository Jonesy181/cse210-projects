public class SpecimenLabel
{
    public string GenerateLabel(Fossil fossil)
    {
        return "================================\n" +
               "         SPECIMEN LABEL\n" +
               "================================\n" +
               fossil.GetDescription() + "\n" +
               "================================";
    }
}