class BirdCount
{
    private int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
    }

    public static int[] LastWeek()
    {
        return [0, 2, 5, 3, 7, 8, 4];
    }

    public int Today()
    {
        return birdsPerDay[birdsPerDay.Count() - 1];
    }

    public void IncrementTodaysCount()
    {
        birdsPerDay[birdsPerDay.Count() - 1] += 1;
    }

    public bool HasDayWithoutBirds()
    {
        bool zero = false;
        foreach (int day in birdsPerDay)
        {
            if (day == 0) {
                zero = true;
                break;
            }
        }
        return zero;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int birds = 0;
        int days = numberOfDays < birdsPerDay.Count() ? numberOfDays : birdsPerDay.Count();
        for (int i = 0; i < days; i++)
        {
            birds += birdsPerDay[i];
        }
        return birds;
    }

    public int BusyDays()
    {
        int day = 0;
        for (int i = 0; i < birdsPerDay.Count(); i++)
        {
            if (birdsPerDay[i] >= 5)
            {
                day++;
            }
        }
        return day;
    }
}
