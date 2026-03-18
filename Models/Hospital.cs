namespace HospitalSystem.Models;

public class Hospital
{
    private readonly Dictionary<string, Ward> _wards = new(StringComparer.OrdinalIgnoreCase);

    public string Name { get; }
    public IReadOnlyDictionary<string, Ward> Wards => _wards;

    public Hospital(string name)
    {
        Name = name;
    }

    public void AddWard(Ward ward)
    {
        _wards[ward.Name] = ward;
    }

    public Ward GetWard(string name)
    {
        if (!_wards.TryGetValue(name, out var ward))
            throw new KeyNotFoundException($"Ward '{name}' does not exist in this hospital.");

        return ward;
    }

    public BedOccupancyReport GetOccupancyReport()
    {
        return new BedOccupancyReport(Name, _wards.Values.ToList());
    }
}
