using System.ComponentModel.Design;
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;

namespace Lesson6
{
    internal class Operation
    {
        public string Description { get; set; }
        public DateTime Date { get; set; }

        public Operation(string description)
        {
            Description = description;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy HH:mm:ss} - {Description}";
        }
    }

    class Menu
    {
        private readonly string[] Emeliyyatlar =
            {
                "Balans",
                "Nagd Pul",
                "Edilen emeliyyatlarin siyahisi",
                "Kardan karta kocurme",
                "Cixis"
            };

        public int ShowMenu(Client client)
        {
            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();

                Console.WriteLine($"{client.Name} {client.Surname} xos gelmisiniz");
                Console.WriteLine($"Zehmet olmasa asaqidakilerden birini secin");

                for (int i = 0; i < Emeliyyatlar.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"-> {Emeliyyatlar[i]} <-");
                        Console.ResetColor();
                    }
                    else
                        Console.WriteLine(Emeliyyatlar[i]);
                }

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex--;

                        if (selectedIndex < 0)
                            selectedIndex = Emeliyyatlar.Length - 1;

                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex++;

                        if (selectedIndex >= Emeliyyatlar.Length)
                            selectedIndex = 0;

                        break;
                    case ConsoleKey.Enter:
                        return selectedIndex;
                }
            }
        }
    }

    internal class Program
    {
        static int ShowOperationHistoryMenu()
        {
            string[] options =
            {
                "Son 1 gun",
                "Son 5 gun",
                "Son 10 gun"
             };

            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("Emeliyyat tarixcesi:");

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"-> {options[i]} <-");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine(options[i]);
                    }
                }

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex--;

                        if (selectedIndex < 0)
                            selectedIndex = options.Length - 1;

                        break;

                    case ConsoleKey.DownArrow:
                        selectedIndex++;

                        if (selectedIndex >= options.Length)
                            selectedIndex = 0;

                        break;

                    case ConsoleKey.Enter:
                        return selectedIndex;
                }
            }
        }

        static public readonly int[] MoneyChoice =
        {
            10,
            20,
            50,
            100
        };
        static public readonly string[] MoneyChoiceString =
        {
            "10",
            "20",
            "50",
            "100",
            "Diger (Istediyiniz meblegi ozunuz qeyd edin)"
        };

        static int ShowAndSelectMoney()
        {
            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();

                for (int i = 0; i < MoneyChoiceString.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"-> {i + 1} {MoneyChoiceString[i]} AZN <-");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"{i + 1} {MoneyChoiceString[i]} AZN");
                    }
                }

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        {
                            selectedIndex--;

                            if (selectedIndex < 0)
                                selectedIndex = MoneyChoiceString.Length - 1;
                            break;
                        }
                    case ConsoleKey.DownArrow:
                        {
                            selectedIndex++;

                            if (selectedIndex >= MoneyChoiceString.Length)
                                selectedIndex = 0;

                            break;
                        }
                    case ConsoleKey.Enter:
                        {
                            if (selectedIndex == MoneyChoiceString.Length - 1)
                                return -1;
                            return MoneyChoice[selectedIndex];
                        }
                }
            }
        }



        static void Main(string[] args)
        {
            BankCart b1 = new BankCart("UniBank", "AliIsgendarov", "1234567891234567", "1234", "564", new DateTime(2028, 2, 23), 500.65);
            BankCart b2 = new BankCart("Kapital Bank", "NigarMammadova", "4567891234567891", "5678", "321", new DateTime(2029, 5, 15), 1250.80);
            BankCart b3 = new BankCart("ABB", "MuradAliyev", "7891234567891234", "9012", "852", new DateTime(2027, 11, 10), 300.50);
            BankCart b4 = new BankCart("PASHA Bank", "AyselHasanova", "3216549873216549", "3456", "741", new DateTime(2030, 8, 20), 2750.00);
            BankCart b5 = new BankCart("Yelo Bank", "TuralQasimov", "6549873216549873", "7890", "963", new DateTime(2028, 12, 5), 980.25);
            BankCart b6 = new BankCart("Rabitabank", "LeylaKarimova", "1472583691472583", "1122", "159", new DateTime(2029, 3, 30), 4100.75);

            List<BankCart> bankCarts = new List<BankCart>() { b1, b2, b3, b4, b5, b6 };

            Client c1 = new Client("Ali", "Isgendarov", 2500, 18, b1);
            Client c2 = new Client("Nigar", "Mammadova", 1500, 22, b2);
            Client c3 = new Client("Murad", "Aliyev", 2000, 25, b3);
            Client c4 = new Client("Aysel", "Hasanova", 8000, 30, b4);
            Client c5 = new Client("Tural", "Qasimov", 5000, 21, b5);
            Client c6 = new Client("Leyla", "Karimova", 1250.90, 27, b6);

            List<Client> clients = new List<Client>() { c1, c2, c3, c4, c5, c6 };

            Bank bank = new Bank(clients);

            Client client = null;

            while (client == null)
            {
                Console.Write("PIN daxil edin: ");
                string pin = Console.ReadLine();

                client = bank.FindClientByPIN(pin);

                if (client == null)
                    Console.WriteLine("Bu PIN koda aid kart tapilmadi.");
            }

            Menu menu = new Menu();

            try
            {
                while (true)
                {
                    if (client is not null)
                    {
                        int choice = menu.ShowMenu(client);

                        Console.Clear();

                        switch (choice)
                        {
                            case 0:
                                {
                                    Console.WriteLine($"Balansiniz: {client.BANKCART.Balance}");
                                    break;
                                }
                            case 1:
                                {
                                    Console.WriteLine("Ne qeder pub cixartmaq istediyinizi secin:");

                                    int pul = ShowAndSelectMoney();

                                    if (pul == -1)
                                    {
                                        Console.Write("Istediyiniz meblegi daxil edin: ");
                                        pul = int.Parse(Console.ReadLine());
                                    }

                                    if (pul > client.BANKCART.Balance)
                                        throw new Exception("Balansda yeterli qeder mebleg yoxdur!");
                                    else
                                    {
                                        client.BANKCART.Balance -= pul;
                                        client.Operations.Add(new Operation($"{pul} AZN nagdlasdirildi"));
                                    }

                                    Console.WriteLine($"\nBalansinizdan {pul} AZN nagdlasdirildi");

                                    break;
                                }
                            case 2:
                                {
                                    int choice1 = ShowOperationHistoryMenu();

                                    int gunSayi = 0;

                                    switch (choice1)
                                    {
                                        case 0:
                                            gunSayi = 1;
                                            break;

                                        case 1:
                                            gunSayi = 5;
                                            break;

                                        case 2:
                                            gunSayi = 10;
                                            break;
                                    }

                                    DateTime tarix = DateTime.Now.AddDays(-gunSayi);

                                    List<Operation> netice = new List<Operation>();

                                    foreach (var operation in client.Operations)
                                    {
                                        if (operation.Date >= tarix)
                                        {
                                            netice.Add(operation);
                                        }
                                    }

                                    Console.Clear();

                                    if (netice.Count == 0)
                                    {
                                        Console.WriteLine("Secilen muddet ucun emeliyyat yoxdur.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Emeliyyatlar:\n");

                                        foreach (var operation in netice)
                                        {
                                            Console.WriteLine(operation);
                                        }
                                    }

                                    break;
                                }
                            case 3:
                                {
                                    Console.Write("Kocurme etme istediyiniz kartin PAN - ni daxil edin: ");

                                    string newPan = Console.ReadLine();

                                    if (newPan == client.BANKCART.PAN)
                                        throw new Exception("Kartdan oz kartiniza niye kocurme edirsiniz?");

                                    Client receiver = bank.FindClientByPAN(newPan);

                                    if (receiver == null)
                                    {
                                        throw new Exception("Bu PAN-a sahib kart tapilmadi");
                                    }

                                    Console.WriteLine("Ne qeder pub kocurmek istediyinizi secin:");

                                    int pul = ShowAndSelectMoney();

                                    if (pul == -1)
                                    {
                                        Console.Write("Istediyiniz meblegi daxil edin: ");
                                        pul = int.Parse(Console.ReadLine());
                                    }

                                    if (pul > client.BANKCART.Balance)
                                        throw new Exception("Balansda yeterli qeder mebleg yoxdur!");
                                    else
                                    {
                                        client.BANKCART.Balance -= pul;
                                        Client newClient = bank.FindClientByPAN(newPan);
                                        newClient.BANKCART.Balance += pul;

                                        client.Operations.Add(new Operation($"{pul} AZN {newClient.Name} {newClient.Surname} hesabina kocuruldu"));
                                        newClient.Operations.Add(new Operation($"{pul} AZN {client.Name} {client.Surname} hesabindan kocuruldu"));

                                        Console.WriteLine($"{newPan} nomreni PAN a sahib olan karta {pul} AZN kocuruldu!");
                                    }
                                    break;
                                }
                            case 4:
                                {
                                    Console.WriteLine("Finish!");

                                    return;
                                }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Bu PIN e sahib istifadeci yoxdur!");
                    }

                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
