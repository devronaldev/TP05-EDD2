using TP05_EDD2.Controllers;
using TP05.Views.Models;

namespace TP05.Views;

public class OptionHandler
{
    private Contacts Contacts;
    
    public OptionHandler()
    {
        Contacts = new Contacts();
    }
    
    public static int ReadInt(string message)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Entrada inválida. Por favor, digite um número válido.");
        }
    }

    public void Add()
    {
        Console.WriteLine("== ADICIONANDO CONTATO ==");
        Console.Write("Insira o nome do novo contato: ");
        string nome = Console.ReadLine();
    
        Console.Write("Insira o E-mail do novo contato: ");
        string email = Console.ReadLine();

        int day = ReadInt("Insira o dia de nascimento: ");
        int month = ReadInt("Insira o mês de nascimento: ");
        int year = ReadInt("Insira o ano de nascimento: ");

        var telephones = AddPhones();
    
        Contacts.AddContact(new Contact(email, nome, new Date(year, month, day), telephones));
        Console.WriteLine("Contato adicionado com sucesso!");
    }

    public void Search()
    {
        Console.WriteLine("== PROCURANDO CONTATO ==");
        Console.Write("Insira o email do contato: ");
        string email = Console.ReadLine();
        var contact = Contacts.GetContact(new Contact(email));
        if (contact != null)
        {
            Console.WriteLine(contact.ToString());
        }
        else
        {
            Console.WriteLine("Contato não encontrado.");
        }
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    public void Update()
    {
        Console.WriteLine("== ATUALIZANDO CONTATO ==");
        Console.Write("Insira o email do contato: ");
        string email = Console.ReadLine();
        var contact = Contacts.GetContact(new Contact(email));
    
        if (contact != null)
        {
            Console.WriteLine("Dados atuais do contato:");
            Console.WriteLine(contact.ToString());
        
            var updatedContact = ChangeContact(contact);
        
            Contacts.UpdateContact(updatedContact, contact);
            Console.WriteLine("Contato atualizado com sucesso!");
        }
        else
        {
            Console.WriteLine("Contato não encontrado.");
        }
    }

    public void Remove()
    {
        Console.WriteLine("== REMOVENDO CONTATO ==");
        Console.Write("Insira o email do contato: ");
        string email = Console.ReadLine();
        var contactToRemove = Contacts.GetContact(new Contact(email));
    
        if (contactToRemove != null)
        {
            Console.WriteLine(contactToRemove.ToString());

            if (ReadKey("Tem certeza que deseja excluir o contato?"))
            {
                Contacts.RemoveContact(contactToRemove);
                Console.WriteLine("Contato removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Remoção Cancelada!");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Contato não encontrado.");
        }
    }

    public void List()
    {
        Console.WriteLine("== LISTANDO CONTATOS ==");
        foreach (var c in Contacts.Agenda)
        {
            Console.WriteLine(c.ToString());
        }
        
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private Contact ChangeContact(Contact c)
    {
        if (ReadKey("Deseja alterar o nome?"))
        {
            Console.Write("Insira o novo nome: ");
            c.Name = Console.ReadLine();
        }
    
        if (ReadKey("Deseja alterar o e-mail?"))
        {
            Console.Write("Insira o novo e-mail: "); 
            c.Email = Console.ReadLine(); 
        }

        if (ReadKey("Deseja alterar a data de nascimento?"))
        {
            int day = OptionHandler.ReadInt("Insira o dia de nascimento: ");
            int month = OptionHandler.ReadInt("Insira o novo mês: ");
            int year = OptionHandler.ReadInt("Insira o ano de nascimento: ");
            c.Birthday = new Date(year, month, day);
        }
    
        if (ReadKey("Deseja adicionar telefones?"))
        {
            c.AddTelephoneRange(AddPhones());
        }

        return c;
    }

    private bool ReadKey(string message)
    {
        Console.WriteLine(message);
        Console.Write("Insira o key (S/N): ");
        if (Console.ReadLine().ToLower() == "s")
        {
            return true;
        }
        return false;
    }

    public List<Telephone> AddPhones()
    {
        Console.WriteLine("= ADICIONANDO TELEFONES =");
        var telephones = new List<Telephone>();
        while (true)
        {
            Console.Write("Insira o novo número (ex: 94002-8922): ");
            string number = Console.ReadLine();
            Console.Write("Insira o tipo de telefone: ");
            string type = Console.ReadLine();
            telephones.Add(new Telephone(number, type));
            if (!ReadKey("Você deseja adicionar mais Telefones?"))
            {
                break;
            }
        }
        return telephones;
    }
}