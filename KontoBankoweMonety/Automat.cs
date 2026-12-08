using System;
using System.Collections.Generic;
using System.Text;

namespace KontoBankoweMonety
{
    internal abstract class Automat
    {
        protected int _iloscmonet = 0 ;
        public int IloscMonet
        {
            get { return _iloscmonet; }
        }
        public int przyjete = 0;
        public int zwrocone = 0;
        protected int maksymalnaPojemnoscMonet = 10;

        protected readonly decimal[] _przyjmowaneMonety = new decimal[] { 5, 2, 1, 0.5m, 0.2m, 0.1m };
        protected List<decimal> _przyjeteMonety = new List<decimal>();

        protected abstract string Nazwa{get;}

        //1 - pojemnik na monety
        //2 - wypisywanie monet
    }
}
