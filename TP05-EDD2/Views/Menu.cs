namespace TP05.Views;

public class Menu
{
    private OptionHandler Handler { get; }
    
    public Menu()
    {
        Handler = new OptionHandler();
    }
    
    public void Init()
    {
        while (true)
        {
            Options();
        }
    }
    
    public void Options()
    {
        Console.Clear();
        Console.WriteLine("=== Menu ===");
        Console.WriteLine("0. Sair");
        Console.WriteLine("1. Adicionar Contato");
        Console.WriteLine("2. Pesquisar Contato");
        Console.WriteLine("3. Alterar Contato");
        Console.WriteLine("4. Remover Contato");
        Console.WriteLine("5. Listar Contatos");
        int opt = OptionHandler.ReadInt("Insira a opção desejada: ");
        SwitchOptions(opt);
    }

    public void SwitchOptions(int option)
    {
        switch (option)
        {
            case 0: Environment.Exit(0); break;
            case 1: Handler.Add(); break;
            case 2: Handler.Search(); break;
            case 3: Handler.Update(); break;
            case 4: Handler.Remove(); break;
            case 5: Handler.List(); break;
            default:
                Console.WriteLine($"Opção {option} não existe.");
                Console.WriteLine("Clique em qualquer botão para retornar ao menu...");
                Console.ReadKey();
                break;
        }
    }
}