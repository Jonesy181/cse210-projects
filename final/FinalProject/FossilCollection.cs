#nullable enable //This allows a search for a fossil to pull a null if none is found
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

        if (FindById(fossil.GetId()) != null)
        {
            return false;
        }

        _fossils.Add(fossil);
        return true;
    }

    public bool RemoveFossil(string id)
    {
        Fossil? fossil = FindById(id);

        if (fossil == null)
        {
            return false;
        }

        return _fossils.Remove(fossil);
    }

    public Fossil? FindById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        foreach (Fossil fossil in _fossils)
        {
            if (string.Equals(fossil.GetId(), id.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return fossil;
            }
        }

        return null;
    }

    public bool UpdateFossilId(string currentId, string newId)
    {
        if (string.IsNullOrWhiteSpace(newId))
        {
            throw new ArgumentException("The new ID cannot be blank.", nameof(newId));
        }

        Fossil? fossil = FindById(currentId);

        if (fossil == null)
        {
            return false;
        }

        Fossil? existingFossil = FindById(newId);

        if (existingFossil != null && !object.ReferenceEquals(existingFossil, fossil))
        {
            return false;
        }

        fossil.UpdateId(newId.Trim());
        return true;
    }

    public List<Fossil> SearchByName(string name)
    {
        string searchText = ValidateSearchText(name);
        List<Fossil> results = new List<Fossil>();

        foreach (Fossil fossil in _fossils)
        {
            if (fossil.GetName().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(fossil);
            }
        }

        return results;
    }

    public List<Fossil> SearchByPeriod(string period)
    {
        string searchText = ValidateSearchText(period);
        List<Fossil> results = new List<Fossil>();

        foreach (Fossil fossil in _fossils)
        {
            if (string.Equals(fossil.GetGeologicalPeriod(), searchText, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(fossil);
            }
        }

        return results;
    }

    public List<Fossil> SearchByType(string typeName)
    {
        string searchText = ValidateSearchText(typeName);
        List<Fossil> results = new List<Fossil>();

        if (!searchText.EndsWith("Fossil", StringComparison.OrdinalIgnoreCase))
        {
            searchText += "Fossil";
        }

        foreach (Fossil fossil in _fossils)
        {
            if (string.Equals(fossil.GetType().Name, searchText, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(fossil);
            }
        }

        return results;
    }

    public IReadOnlyList<Fossil> GetAllFossils()
    {
        return _fossils.AsReadOnly();
    }

    private static string ValidateSearchText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Search text cannot be blank.", nameof(value));
        }

        return value.Trim();
    }
}