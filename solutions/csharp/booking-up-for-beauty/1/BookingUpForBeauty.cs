static class Appointment
{
    public static DateTime Schedule(string appointmentDateDescription)
    {
        return DateTime.Parse(appointmentDateDescription);
    }

    public static bool HasPassed(DateTime appointmentDate)
    {
        return appointmentDate < DateTime.Now;
    }

    public static bool IsAfternoonAppointment(DateTime appointmentDate)
    {
        int time = int.Parse(appointmentDate.ToString("HH"));
        return (time >= 12 && time < 18);
    }

    public static string Description(DateTime appointmentDate)
    {
        return $"You have an appointment on {appointmentDate}.";
    }

    public static DateTime AnniversaryDate()
    {
        DateTime anniversary = DateTime.Parse("09/15/2019 00:00:00");
        while (anniversary.Year < DateTime.Now.Year)
        {
            anniversary = anniversary.AddYears(1);
        }
        return anniversary;
    }
}
