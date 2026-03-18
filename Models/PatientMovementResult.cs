namespace HospitalSystem.Models;

public class PatientMovementResult
{
    public bool Success { get; }
    public string Message { get; }

    private PatientMovementResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public static PatientMovementResult Ok(string message) => new(true, message);
    public static PatientMovementResult Fail(string message) => new(false, message);

    public override string ToString() => Message;
}
