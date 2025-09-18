namespace TP05.Views.Models;

public class Telephone
{
    public string Number { get; set; }
    public string Type { get; set; }
    public bool Main { get; set; }

    public Telephone(string number, string type)
    {
        Number = number;
        Type = type;
    }
}