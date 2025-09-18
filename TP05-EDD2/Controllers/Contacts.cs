using TP05.Views.Models;

namespace TP05_EDD2.Controllers;

public class Contacts
{
    public List<Contact> Agenda { get; set; } = new List<Contact>();

    public bool AddContact(Contact c)
    {
        if (Agenda.FirstOrDefault(contact => contact.Email == c.Email) == null)
        {
            Agenda.Add(c);
            return true;
        }
        return false;
    }

    public Contact? GetContact(Contact c)
    {
        return Agenda.FirstOrDefault(contact => contact.Email == c.Email);
    }

    public bool RemoveContact(Contact c)
    {
        return Agenda.Remove(c);
    }

    public bool UpdateContact(Contact updatedContact, Contact c)
    {
        int index = Agenda.FindIndex(contact => contact.Equals(c));
        if (index != -1)
        {
            Agenda[index] = updatedContact;
            return true;
        }
        return false;
    }
}