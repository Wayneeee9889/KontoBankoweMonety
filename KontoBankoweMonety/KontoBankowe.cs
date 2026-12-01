using System;
using System.Collections.Generic;
using System.Text;

namespace KontoBankoweMonety
{
    internal class KontoBankowe
    {
        Random rnd = new Random();
       
        private decimal _saldo;
        private string _wlasciciel;
        private int _pin;
        private string _numerKonta;
       
        private List<decimal> _historiaWplat = new List<decimal>();
        



        public string NumerKonta
        {
            get
            {
                return _numerKonta;
            }
            set { }
            
        }


        public decimal Saldo
        {
            get
            {
                return _saldo;
            }
            set
            {
                if (value >= 0)
                {
                    _saldo = value;
                }
                else
                {
                    Console.WriteLine("Błąd: Saldo nie może być ujemne");
                }
            }
        }

        public int Pin
        {
            get
            {
                return _pin;
            }
            set
            {
                if (value.ToString().Length == 4)
                {
                    _pin = value;
                }
                else
                {
                    _pin = 0000;
                    throw new ArgumentException("Błąd: Pin ma mieć dokładnie 4 cyfry.");
                }
            }
        }

        public string Wlascicel
        {
            get
            {
                return _wlasciciel;
            }
            set
            {
                //walidacja
                if (value == string.Empty)
                {
                    throw new ArgumentException("Błąd: nazwa wlaściciela nie może być pusta!");
                }
                else
                {
                    _wlasciciel = value;
                }
            }
        }

        public KontoBankowe(string nowyWlasciciel, int ustawionyPin)
        {
            Wlascicel = nowyWlasciciel;    
            _saldo = 0;
            Pin = ustawionyPin;
            
       
            Console.WriteLine($"Ustawiono nowy pin dla konta {_wlasciciel}");


            
            int liczbaLiczbWSekwencjiNumeru = 24;

            for (int i = 0; i < liczbaLiczbWSekwencjiNumeru; i++)
            {
                var nastepnaLiczbaNumeru = rnd.Next(0, 10);
                _numerKonta = _numerKonta += nastepnaLiczbaNumeru.ToString();
            }

        }



// numer musi być generowany wraz z utworzeniem konta

        public void historiaTranzakcji()
        {
            //historia tranzakcji (liczymy ile monet wrzuciliśmy i w jakiej kwocie)

        }
        public void StanKonta()
        {
             
            Console.WriteLine("Stan wrzuconych monet w automacie: ");
            Console.WriteLine($"Wlaściciel: {_wlasciciel}  |Saldo: {_saldo} |Nr konta: {_numerKonta}");
            Console.WriteLine("<=======================>");
            Console.WriteLine("");
        }
        public void Wplac(decimal nominal)
        {
            Saldo += nominal;
        }

        public void Wyplac(decimal kwota)
        {
            if( kwota < 0 || kwota > Saldo) 
            {
                Console.WriteLine("Nie wystarczająco środków na koncie");
                return;
            }
            Saldo -= kwota;
        }
        public void WypiszHistorieWplat(KontoBankowe konto)
        {
            if(_historiaWplat.Count == 0)
            {
                Console.WriteLine("Brak wplat");
                return;
            }
            for (int i = 0; i < _historiaWplat.Count; i++)
            {
                Console.WriteLine($"{i + 1}. Wplata{_historiaWplat[i]:C}");
            }

        }
        
    }
}
