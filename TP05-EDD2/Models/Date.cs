namespace TP05.Views.Models;

public class Date
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Day { get; set; }

    public Date(int  year, int month, int day)
    {
        SetDate(year, month, day);
    }

    public void SetDate(int year, int month, int day)
    {
        Year = year;
        Month = month;
        Day = day;
    }

    public override string ToString()
    {
        return $"{Day}/{Month}/{Year}";
    }
}