using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace KontoBankoweMonety
{
    internal class Bankomat
    {
        private decimal _saldoBankowe;
        public decimal SaldoBankowe
        {
            get { return _saldoBankowe; }
        }

        private readonly decimal[] _przyjmowaneMonety = new decimal[] { 5, 2, 1, 0.5m, 0.2m, 0.1m };
        private List<decimal> _przyjeteMonety = new List<decimal>();

        public void ZaladujMonety(string Moneta)
        {
            string[] Monety = Moneta.Split(" ");
            foreach (string jednaMoneta in Monety)
            {
                bool CzyUdanyParse = decimal.TryParse(jednaMoneta, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal WartoscMonety);
                if (!CzyUdanyParse)
                {
                    Console.WriteLine("Nieudany odczyt monety.");
                    return;
                }
                bool Nieprawidlowa = true;
                foreach (decimal nominal in _przyjmowaneMonety)
                {
                    if (WartoscMonety == nominal)
                    {
                        _saldoBankowe += nominal;
                        _przyjeteMonety.Add(nominal);
                        Console.WriteLine($"Przyjęto monetę {WartoscMonety}. Wrzucono {WartoscMonety} zł.");
                        Nieprawidlowa = false;
                        break;
                    }
                }
                if (Nieprawidlowa)
                {
                    Console.WriteLine($"Moneta {WartoscMonety} nie jest w zakresie rozpoznanych nominałów monet");
                }
            }
        }
        public void Wyplac(KontoBankowe konto, decimal kwota, int Pin)
        {
            if (Pin == konto.Pin)
            {
                if (kwota > _saldoBankowe || kwota < 0)
                {
                    Console.WriteLine("Błąd! Nie starczy monet w bankomacie żeby wypłacić.");
                    return;
                }
                konto.Wyplac(kwota);
                Console.WriteLine($"Wypłacono {kwota:c2}. Otrzymałeś ...");
            }

        }
    }
}
