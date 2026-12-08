using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace KontoBankoweMonety
{
    internal class Wplatomat : Automat
    {
        protected override string Nazwa
        {
            get { return "Wplatomat"; }
        }

        //private int _iloscmonet;
        //public int IloscMonet
        //{
        //    get { return _iloscmonet; }
        //}
        //int przyjete = 0;
        //int zwrocone = 0;
        //int maksymalnaPojemnoscMonet = 10;


        ////private readonly Dictionary<decimal, int> _iloscmonet = new();


        //private readonly decimal[] _przyjmowaneMonety = new decimal[] { 5, 2, 1, 0.5m, 0.2m, 0.1m };


        public void WrzucMonete(KontoBankowe konto, int Pin, string Monety)
        {
            string ujednoliconyTekst = Monety.Replace(',', '.');
            string[] Moneta = ujednoliconyTekst.Split(' ');
            //zamieniamy przycinki na kropki

            if (Pin == konto.Pin)
            {

                //sprawdzamy czy pin jest poprawnie podany

                foreach (string moneta in Moneta)
                {
                    bool czyUdanyParse = decimal.TryParse(moneta, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal wartoscMonety);
                    //konwertujemy string na decimal
                    if (!czyUdanyParse)
                    //sprawdzamy czy udało się przekonwertować
                    {
                        Console.WriteLine("Nieudany odczyt monety");
                        zwrocone++;
                        return;
                    }
                    //sprawdż czy rzucona moneta jest z zakresu _przyjmowaneMonety

                    bool Nierozpoznana = true;

                    foreach (decimal nominal in _przyjmowaneMonety)
                    {

                        if (przyjete < maksymalnaPojemnoscMonet)
                        {
                            if (wartoscMonety == nominal)
                            {
                                konto.Wplac(nominal);
                                _iloscmonet++;
                                Console.WriteLine($"Przyjęto monetę: {wartoscMonety}. Wrzucono: {wartoscMonety} zł");
                                przyjete++;
                                Nierozpoznana = false;
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Maksymalna ilość monet została pzrekroczona!");
                            zwrocone++;
                            break;
                        }
                    }
                    if (Nierozpoznana)
                    {
                        Console.WriteLine($"Monetę {wartoscMonety} jest nierozpoznana lub nie jest w zakresie");
                        zwrocone++;
                    }

                }
                Console.WriteLine($"przyjęto: {przyjete}, odrzucono {zwrocone}");
            }
            else
            {
                Console.WriteLine("Niepoprawny pin");
            }
        }

        public void Wyplac(KontoBankowe konto, int Pin, string Kwota)
        { 
            if (Pin == konto.Pin)
            {
                
                    bool czyUdanyParse = decimal.TryParse(Kwota, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal KwotaDoWyplaty);
                    //konwertujemy string na decimal
                    if (!czyUdanyParse)
                    //sprawdzamy czy udało się przekonwertować
                    {
                        Console.WriteLine("Nieudany odczyt kwoty");
                        return;
                    }
                    else
                    {
                        if(KwotaDoWyplaty > konto.Saldo)
                        {
                        Console.WriteLine("Nie wystarczająco środków na koncie");
                        return;
                        }
                        else
                        {
                        Console.WriteLine($"Wyplacono: {KwotaDoWyplaty}");
                        Console.WriteLine("");
                        konto.Saldo -= KwotaDoWyplaty;
                        }
                    }
            }
            else
            {
                Console.WriteLine("Niepoprawny pin");
            }
            }
        }
    }

    



