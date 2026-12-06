using System;
using System.Collections.Generic;

public class FossilCollection
{
    private List<Fossil> _fossils;

    public FossilCollection()
    {
        _fossils = new List<Fossil>();
    }

    public bool AddFossil(Fossil fossil)
    {
        if (fossil == null)
        {
            return false;
        }

        foreach (Fossil existingFossil in _fossils)
        {
            if (string.Equals(existingFossil.GetId(), fossil.GetId(), StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        _fossils.Add(fossil);
        return true;
    }

    public IReadOnlyList<Fossil> GetAllFossils()
    {
        return _fossils.AsReadOnly();
    }
}