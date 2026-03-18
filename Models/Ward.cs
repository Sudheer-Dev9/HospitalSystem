namespace HospitalSystem.Models;

public class Ward
{
    private readonly List<Patient> _occupants = new();

    public string Name { get; }
    public int Capacity { get; }
    public int OccupiedBeds => _occupants.Count;
    public int AvailableBeds => Capacity - OccupiedBeds;
    public bool IsFull => OccupiedBeds >= Capacity;

    public IReadOnlyList<Patient> Patients => _occupants.AsReadOnly();

    public Ward(string name, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ward name cannot be empty.", nameof(name));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero");

        Name = name;
        Capacity = capacity;
    }

    // Pre-populate the ward to simulate existing patients without creating Patient objects for them
    public void SetInitialOccupancy(int count)
    {
        if (count < 0 || count > Capacity)
            throw new ArgumentOutOfRangeException(nameof(count), $"Initial occupancy must be between 0 and {Capacity}.");

        _occupants.Clear();
        for (int i = 0; i < count; i++)
            _occupants.Add(new Patient($"Existing Patient {i + 1}"));
    }

    public bool TryAdmit(Patient patient)
    {
        if (IsFull)
            return false;

        _occupants.Add(patient);
        return true;
    }

    public bool RemovePatient(Patient patient)
    {
        return _occupants.Remove(patient);
    }

    public bool Contains(Patient patient)
    {
        return _occupants.Contains(patient);
    }

    public override string ToString() => Name;
}
