namespace HospitalSystem.Models;

public class Patient
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public bool IsDeceased { get; private set; }
    public DateTime? DateOfDeath { get; private set; }

    public Patient(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Patient name cannot be empty.", nameof(name));

        Name = name;
    }

    public void MarkDeceased(DateTime dateOfDeath)
    {
        IsDeceased = true;
        DateOfDeath = dateOfDeath;
    }

    public override string ToString() => Name;
}
