using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace KontoBankoweMonety
{
    internal class Automat
    {

        private int _iloscmonet;
        private readonly int maksymalnaLiczbaM = 10;

        public int IloscMonet
        {
            get { return _iloscmonet; }
        }

        private readonly decimal[] _przyjmowaneMonety = new decimal[] { 5, 2, 1, 0.5m, 0.2m, 0.1m };

        public void WrzucMonete(KontoBankowe konto, int Pin, string Monety)
        {
            string[] Moneta = Monety.Split(" ");
            //string monetaUjednoliconyZapis = Monety.Replace(",", ".");

            if (Pin == konto.Pin){

                foreach (string moneta in Moneta)
                {
                    
                    bool czyUdanyParse = decimal.TryParse(moneta, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal wartoscMonety);

                    if (!czyUdanyParse)
                    {
                        Console.WriteLine("Nieudany odczyt monety");
                        return;
                    }
                    //sprawdż czy rzucona moneta jest z zakresu _przyjmowaneMonety
                    bool Nierozpoznana = true;
                    foreach (decimal nominal in _przyjmowaneMonety)
                    {
                        if (wartoscMonety == nominal)
                        {
                            konto.Wplac(nominal);
                            _iloscmonet++;
                            Console.WriteLine($"Przyjęto monetę: {wartoscMonety}. Wrzucono: {wartoscMonety} zł");
                            Nierozpoznana = false;
                            break;
                        }

                    }
                    if (Nierozpoznana)
                    {
                        Console.WriteLine($"Monetę {wartoscMonety} jest nierozpoznana lub nie jest w zakresie");
                    }
                }
            }
            else
            {
                Console.WriteLine("Niepoprawny pin");
            }
        }
        //public void PokazMonety()

        //{
        //    Console.WriteLine(_iloscmonet);
        //}

    }
}
