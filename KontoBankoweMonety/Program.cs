namespace KontoBankoweMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KontoBankowe KontoJana = new KontoBankowe("Jan" , 1234);

            Automat automat = new Automat();


            automat.WrzucMonete(KontoJana, 1234, "0,2 0.2 5 0.5 6");
            KontoJana.StanKonta();

            automat.WrzucMonete(KontoJana, 1234,  "0.5 0.2 0.6 5");
            KontoJana.StanKonta();

            automat.WrzucMonete(KontoJana, 1234, "0.5");
            KontoJana.StanKonta();

            automat.WrzucMonete(KontoJana, 1234, "0.560");
            KontoJana.StanKonta();

            automat.WrzucMonete(KontoJana, 1234, "");

            KontoBankowe KontoB = new KontoBankowe("sdadd", 2987 );

            KontoB.StanKonta();

// <----------- Niespełnione zadania ------------->
// -Program nie przymuje liczb z przycinkiem
// -Nie ma historii tranzakcji
// -Nie liczy ilości monet
// -Po liczbie z przycinkiem przestaje działać
        }
    }
}
