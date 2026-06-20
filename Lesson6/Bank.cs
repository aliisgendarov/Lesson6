using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson6
{
    internal class Bank
    {
        public List<Client> Clients { get; set; }

        public Bank(List<Client> clients)
        {
            Clients = clients;
        }

        public void Show()
        {
            Console.WriteLine("Clients:");

            foreach (var client in Clients)
            {
                Console.WriteLine(client);
            }
        }

        public Client FindClientByPIN(string pin)
        {
            foreach (var client in Clients)
            {
                if (client.BANKCART.PIN == pin)
                    return client;
            }

            return null;
        }

        public Client FindClientByPAN(string pan)
        {
            foreach (var client in Clients)
            {
                if (client.BANKCART.PAN == pan)
                    return client;
            }

            return null;
        }

        public Client ShowTC(string pin, string pan)
        {
            foreach (var client in Clients)
            {
                if (client.BANKCART.PIN == pin &&
                    client.BANKCART.PAN == pan)
                {
                    return client;
                }
            }

            return null;
        }


    }
}
