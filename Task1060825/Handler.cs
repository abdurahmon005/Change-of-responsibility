using System;

namespace Task1060825
{
    abstract class Handler
    {
        protected Handler next;
        public void SentNext(Handler next)
        {
            this.next = next;

        }
        public abstract void Handle(int total);
    }
    class Yuztalik : Handler
    {

        public override void Handle(int summa)
        {
            int soni = summa / 100000;
            summa %= 100000;

            if (soni > 0)
            {
                Console.WriteLine($"{soni} ta 100 000 so'mlik");
            }
            if (next != null && summa > 0)
            {
                next.Handle(summa);
            }
        }
    }
    class Elliktalik : Handler
    {

        public override void Handle(int summa)
        {
            int soni = summa / 50000;
            summa %= 50000;

            if (soni > 0)
            {
                Console.WriteLine($"{soni} ta 50 000 so'mlik");
            }
            if (next != null && summa > 0)
            {
                next.Handle(summa);
            }
        }
    }

    class Onktalik : Handler
    {

        public override void Handle(int summa)
        {
            int soni = summa / 10000;
            summa %= 10000;

            if (soni > 0)
            {
                Console.WriteLine($"{soni} ta 10 000 so'mlik");
            }
            if (next != null && summa > 0)
            {
                next.Handle(summa);
            }
        }
    }
    class Beshtalik : Handler
    {

        public override void Handle(int summa)
        {
            int soni = summa / 5000;
            summa %= 5000;

            if (soni > 0)
            {
                Console.WriteLine($"{soni} ta 5 000 so'mlik");
            }
            if (next != null && summa > 0)
            {
                next.Handle(summa);
            }
        }
    }

    class Mingtalik : Handler
    {

        public override void Handle(int summa)
        {
            int soni = summa / 1000;
            summa %= 1000;

            if (soni > 0)
            {
                Console.WriteLine($"{soni} ta 1 000 so'mlik");
            }
            if (next != null && summa>0)
            {
                next.Handle(summa);
            }
        }
    }
}


