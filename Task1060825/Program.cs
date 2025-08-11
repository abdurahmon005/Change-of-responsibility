using System;
using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;

namespace Task1060825
{
         class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Summani kirit: ");
            int sum = int.Parse(Console.ReadLine());

            var yuzming = new Yuztalik();
            var ellikming = new Elliktalik();
            var onming = new Onktalik();
            var beshming = new Beshtalik();
            var mingsom = new Mingtalik();

            yuzming.SentNext(ellikming);
            ellikming.SentNext(onming);
            onming.SentNext(beshming);
            beshming.SentNext(mingsom);
            mingsom.SentNext(beshming);


            yuzming.Handle(sum);

        }

    }
}



//Usul-1
//int[] kupyura = { 100000,50000,10000,5000,1000 };

//foreach (var item in kupyura)
//{
//   int soni = summa / item;
//    summa %= item;

//    if (soni != 0)
//    {
//        Console.WriteLine($"{soni} ta {item} so'mlik");
//    }

//}  





//Usul-2
//using System;
//using System.Data.SqlTypes;
//using System.Security.Cryptography.X509Certificates;

//namespace Task1060825
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.Write("summani kiriting: ");
//            int summa = int.Parse(Console.ReadLine());

//            summa = Yuzming(summa);
//            summa = Ellikming(summa);
//            summa = Onming(summa);
//            summa = Beshming(summa);
//            summa = Ming(summa);

//        }

//        public static int Yuzming(int sum)
//        {
//            int soni = sum / 100000;
//            sum %= 100000;
//            if (soni > 0)
//            {
//                Console.WriteLine($"1000 ming somlik {soni} ta");
//            }
//            return sum;

//        }
//        public static int Ellikming(int sum)
//        {

//            int soni = sum / 50000;
//            sum %= 50000;

//            if (soni > 0)
//            {
//                Console.WriteLine($"50 ming somlik {soni} ta");
//            }
//            return sum;
//        }
//        public static int Onming(int sum)
//        {
//            int soni = sum / 10000;
//            sum %= 10000;

//            if (soni > 0)
//            {
//                Console.WriteLine($"10 ming somlik {soni} ta");
//            }
//            return sum;
//        }
//        public static int Beshming(int sum)
//        {
//            int soni = sum / 5000;
//            sum %= 5000;

//            if (soni > 0)
//            {
//                Console.WriteLine($"5 ming somlik {soni} ta");
//            }
//            return sum;
//        }
//        public static int Ming(int sum)
//        {
//            int soni = sum / 1000;
//            sum %= 1000;

//            if (soni > 0)
//            {
//                Console.WriteLine($"1 ming somlik {soni} ta");
//            }
//            return sum;
//        }

//    }
//}


