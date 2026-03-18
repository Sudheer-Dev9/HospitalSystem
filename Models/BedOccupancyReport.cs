namespace HospitalSystem.Models;

public class BedOccupancyReport
{
    public string HospitalName { get; }
    public DateTime GeneratedAt { get; }
    public IReadOnlyList<WardOccupancy> WardSummaries { get; }

    public int TotalBeds => WardSummaries.Sum(w => w.Capacity);
    public int TotalOccupied => WardSummaries.Sum(w => w.Occupied);
    public int TotalAvailable => WardSummaries.Sum(w => w.Available);

    public BedOccupancyReport(string hospitalName, IEnumerable<Ward> wards)
    {
        HospitalName = hospitalName;
        GeneratedAt = DateTime.Now;
        WardSummaries = wards.Select(w => new WardOccupancy(w)).ToList().AsReadOnly();
    }

    public override string ToString()
    {
        var lines = new List<string>
        {
            $"--- Bed Occupancy Report: {HospitalName} ({GeneratedAt:dd MMM yyyy HH:mm}) ---",
            $"{"Ward",-15} {"Capacity",10} {"Occupied",10} {"Available",10} {"% Full",10}",
            new string('-', 60)
        };

        foreach (var summary in WardSummaries)
        {
            double pct = summary.Capacity > 0 ? (double)summary.Occupied / summary.Capacity * 100 : 0;
            lines.Add($"{summary.WardName,-15} {summary.Capacity,10} {summary.Occupied,10} {summary.Available,10} {pct,9:F1}%");
        }

        lines.Add(new string('-', 60));

        double totalPct = TotalBeds > 0 ? (double)TotalOccupied / TotalBeds * 100 : 0;
        lines.Add($"{"TOTAL",-15} {TotalBeds,10} {TotalOccupied,10} {TotalAvailable,10} {totalPct,9:F1}%");
        lines.Add(new string('-', 60));

        return string.Join(Environment.NewLine, lines);
    }
}

public class WardOccupancy
{
    public string WardName { get; }
    public int Capacity { get; }
    public int Occupied { get; }
    public int Available { get; }

    public WardOccupancy(Ward ward)
    {
        WardName = ward.Name;
        Capacity = ward.Capacity;
        Occupied = ward.OccupiedBeds;
        Available = ward.AvailableBeds;
    }
}
