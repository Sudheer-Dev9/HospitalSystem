using HospitalSystem.Models;

namespace HospitalSystem.Services;

public static class HospitalFactory
{
    public static Hospital CreateWithDefaultWards()
    {
        var hospitalarea = new Hospital("City General Hospital");

        hospitalarea.AddWard(new Ward("Cardiology", 15));
        hospitalarea.AddWard(new Ward("Renal", 10));
        hospitalarea.AddWard(new Ward("A&E", 20));
        hospitalarea.AddWard(new Ward("Critical Care", 8));


        return hospitalarea;
    }
}
