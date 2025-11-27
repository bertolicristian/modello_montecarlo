namespace modello_montecarlo
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            int a1 = 0, a2 = 0;
            double area1, area2;

            Console.WriteLine("numero di lanci da effettuare?");
            double lanciMax = Convert.ToInt32(Console.ReadLine());

            var random = new Random();

           for (int i = 1; i <= lanciMax; i++)
            {
                

                double random1 = random.Next(21);
                double random2 = random.Next(11);

                Console.WriteLine("x " + i + " è " + random1);
                Console.WriteLine("y " + i + " è " + random2);

                if (random1<=10)
                {
                    a1++;
                }

                else
                {
                    a2++;
                }

            }

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine(a1);
            Console.WriteLine(a2);

            area1 = a1 / lanciMax;
            area2 = a2 / lanciMax;

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("l' area del rettamgolo sinistro è " + area1);
            Console.WriteLine ("l' area del rettangolo destro è " + area2);


        }
    }
}
