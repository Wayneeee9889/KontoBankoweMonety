namespace KontoBankoweMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe KontoJana = new KontoBankowe("Jan" , 1234);

            Wplatomat wplatomat = new Wplatomat();


            wplatomat.WrzucMonete(KontoJana, 1234, "0,2 0.2 5 0.5 6");
            KontoJana.StanKonta();


            wplatomat.WrzucMonete(KontoJana, 1234,  "0.5 0,2 0.6 5 2 2 2 2");
            KontoJana.StanKonta();

            wplatomat.WrzucMonete(KontoJana, 1234, "0,5");
            KontoJana.StanKonta();

            wplatomat.WrzucMonete(KontoJana, 1234, "0.560");
            KontoJana.StanKonta();

            wplatomat.WrzucMonete(KontoJana, 1234, "");

            wplatomat.Wyplac(KontoJana, 1234, "10");
            KontoJana.StanKonta();




            KontoBankowe KontoB = new KontoBankowe("sdadd", 2987 );

            KontoB.StanKonta();

            decimal[] HistoriaWplat = new decimal[1];
                List<decimal> ListaHistoriiWplat = new List<decimal>();

            // <----------- Niespełnione zadania ------------->
            // -Monety dobiera od największego nominału, biorąc tylko te, które ma w pojemniku
            // -Automat ma ograniczoną pojemność: mieści określoną liczbę monet każdego nominału. Gdy dla danego nominału nie ma już miejsca, automat zwraca monetę i wypisuje komunikat. Taka moneta nie zmienia stanu konta i liczy się jako zwrócona.
            // -na koniec automat podaje, ile monet przyjął, a ile zwrócił.
            // -metoda zaladuj monety dla serwisanta żeby wrzucać monety: po 10 każdego nominału


            //<------------ Spełnione zadania ---------------->
            // -przyjmuje garść monet
            // -liczy ilości monet
            // -metoda Wyplac
            // -zamienia liczby z przycinki na liczby z kropką
            // -funkcja Wplac
            // -metoda ZaladujMonety
            // -pin
            // -numer konta generowany jest automatycznie przy teorzeniu konta bankowego
            // -jeśli na koncie nie wystarcza środków do wypłaty wysyła komunikat o braku środków 
            // -Pokaż, że automat zwraca monetę, gdy nie ma na nią miejsca.
            // -Historia wypłat


        }
    }
}
