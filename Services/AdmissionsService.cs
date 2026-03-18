using HospitalSystem.Models;

namespace HospitalSystem.Services;

public class AdmissionsService
{
    private readonly Hospital _hospital;

    // Tracks which ward each patient is currently in
    private readonly Dictionary<Guid, Ward> _patientLocations = new();

    public AdmissionsService(Hospital hospital)
    {
        _hospital = hospital;
    }

    public PatientMovementResult AdmitPatient(Patient patient, string wardName)
    {
        var ward = _hospital.GetWard(wardName);

        if (ward.IsFull)
            return PatientMovementResult.Fail(
                $"Cannot admit {patient.Name} to {ward.Name}: ward is at full capacity ({ward.Capacity} beds).");

        ward.TryAdmit(patient);
        _patientLocations[patient.Id] = ward;

        return PatientMovementResult.Ok($"{patient.Name} admitted to {ward.Name}.");
    }

    public PatientMovementResult TransferPatient(Patient patient, string destinationWardName)
    {
        if (!_patientLocations.TryGetValue(patient.Id, out var currentWard))
            return PatientMovementResult.Fail($"{patient.Name} is not currently admitted.");

        var destination = _hospital.GetWard(destinationWardName);

        if (destination.Name.Equals(currentWard.Name, StringComparison.OrdinalIgnoreCase))
            return PatientMovementResult.Fail($"{patient.Name} is already in {currentWard.Name}.");

        if (destination.IsFull)
            return PatientMovementResult.Fail(
                $"Cannot transfer {patient.Name} to {destination.Name}: ward is at full capacity ({destination.Capacity} beds).");

        currentWard.RemovePatient(patient);
        destination.TryAdmit(patient);
        _patientLocations[patient.Id] = destination;

        return PatientMovementResult.Ok($"{patient.Name} transferred from {currentWard.Name} to {destination.Name}.");
    }

    public PatientMovementResult DischargePatient(Patient patient, DischargeDestination destination)
    {
        if (!_patientLocations.TryGetValue(patient.Id, out var currentWard))
            return PatientMovementResult.Fail($"{patient.Name} is not currently admitted.");

        currentWard.RemovePatient(patient);
        _patientLocations.Remove(patient.Id);

        if (destination == DischargeDestination.Died)
        {
            patient.MarkDeceased(DateTime.Now);
            return PatientMovementResult.Ok(
                $"{patient.Name} discharged from {currentWard.Name}. Destination: Died. Date of death recorded: {patient.DateOfDeath:dd MMM yyyy HH:mm}.");
        }

        return PatientMovementResult.Ok(
            $"{patient.Name} discharged from {currentWard.Name}. Destination: {destination}.");
    }

    public BedOccupancyReport GetOccupancyReport() => _hospital.GetOccupancyReport();
}
