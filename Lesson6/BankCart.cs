using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson6
{
    internal class BankCart
    {
        public string? BankName { get; set; }
        public string? UserName { get; set; }

        private string? _pan;

        public string? PAN
        {
            get { return _pan; }
            set
            {
                if (String.IsNullOrEmpty(value))
                    throw new Exception("PAN NULL ola bilmez!");
                if (value.Length != 16)
                    throw new Exception("PAN in uzunluqu 16 olmalidir!");
                if (!value.All(char.IsDigit))
                    throw new Exception("Butun characterler reqem olmalidir!");


                _pan = value;
            }
        }

        private string? _pin;

        public string? PIN
        {
            get { return _pin; }
            set
            {
                if (String.IsNullOrEmpty(value))
                    throw new Exception("PIN NULL ola bilmez!");
                if (value.Length != 4)
                    throw new Exception("PIN in uzunluqu 4 olmalidir!");
                if (!value.All(char.IsDigit))
                    throw new Exception("Butun characterler reqem olmalidir!");


                _pin = value;
            }
        }

        private string? _cvc;

        public string? CVC
        {
            get { return _cvc; }
            set
            {
                if (String.IsNullOrEmpty(value))
                    throw new Exception("CVC NULL ola bilmez!");
                if (value.Length != 3)
                    throw new Exception("CVC nin uzunluqu 3 olmalidir!");
                if (!value.All(char.IsDigit))
                    throw new Exception("Butun characterler reqem olmalidir!");

                _cvc = value;
            }
        }

        public DateTime ExpireDate { get; set; }
        public double Balance { get; set; }

        public BankCart(string? bankName, string? userName, string? pan, string? pin, string? cvc, DateTime expireDate, double balance)
        {
            BankName = bankName;
            UserName = userName;
            PAN = pan;
            PIN = pin;
            CVC = cvc;
            ExpireDate = expireDate;
            Balance = balance;
        }

        public override string ToString()
        {
            return $"Bank Name: {BankName}\nUser Name: {UserName}\n PAN: {PAN}\nPin: {PIN}\nCVC: {CVC}\nExpireDate: {ExpireDate.ToLongDateString}\nBalance: {Balance}";
        }
    }
}
