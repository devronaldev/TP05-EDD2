using System.Text;

namespace TP05.Views.Models;

public class Contact
{
    public string Email { get; set; }
    public string Name { get; set; }
    public Date Birthday { get; set; }
    public List<Telephone> Telephones { get; set; }

    public Contact(string email, string name, Date birthday, List<Telephone> telephones)
    {
        Email = email;
        Name = name;
        Birthday = birthday;
        Telephones = new List<Telephone>();
        AddTelephoneRange(telephones);
    }

    public Contact(string email) : this(email, string.Empty, new Date(1, 1, 1), new List<Telephone>())
    {
        
    }
    
    public int GetAge()
    {
        int age = DateTime.Now.Year - Birthday.Year;
        
        if (DateTime.Now.Month < Birthday.Month ||
            (DateTime.Now.Month == Birthday.Month && DateTime.Now.Day < Birthday.Day))
        {
            age--;
        }

        return age;
    }
    
    public void AddTelephone(Telephone t)
    {
        var telephone = Telephones.FirstOrDefault(x => x.Main == true);
        if (telephone != null)
        {
            telephone.Main = false;
        }
        t.Main = true;
        Telephones.Add(t);
    }

    public void AddTelephoneRange(List<Telephone> telephones)
    {
        foreach (var telephone in telephones)
        {
            AddTelephone(telephone);
        }
    }

    public override string ToString()
    {
        StringBuilder str =  new StringBuilder();
        str.AppendLine($"== Contato: {Name} ==");
        str.AppendLine($"Email: {Email}");
        str.AppendLine($"Idade: {GetAge()}");

        str.AppendLine($"== Telefones: {Telephones.Count} ==");
        foreach (Telephone t in Telephones)
        {
            str.AppendLine("= -/- =");
            str.AppendLine($"Principal: {(t.Main ? "Sim" : "Não")}");
            str.AppendLine($"Telefone: {t.Number}");
            str.AppendLine($"Tipo: {t.Type}");
        }
        
        return str.ToString();
    }

    public bool Equals(Contact c)
    {
        if (c.Email == Email)
        {
            return true;
        }
        return false;
    }
    
    public override bool Equals(object? obj)
    {
        
        if (obj is not Contact otherContact)
        {
            return false;
        }
        return Email.Equals(otherContact.Email, StringComparison.OrdinalIgnoreCase);
    }


    public override int GetHashCode()
    {
        return Email.GetHashCode();
    }
}