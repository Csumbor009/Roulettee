namespace _11._20_2.FELADAT
{
    internal class Program
    {
        class Pont
        {
            public int X { get; set; }
            public int Y { get; set; }
            public Pont()
            {
                X = 0;
                Y = 0;
            }
            public Pont(int x, int y)
            {
               X=x;
               Y=y;    
            }
        }
        class Haromszog
        {
           public Pont A { get; set; }
           public Pont B { get; set; }
           public Pont C { get; set; }
          
            public double Kerulet()
            {
                return Oldal(A, B) + Oldal(B, C) + Oldal(A, C);
            }
            public double Terulet()
            {
                double ac = Oldal(A, C);
                double ab = Oldal(A, B);
                double bc = Oldal(B, C);

                double s = (ab + ac + bc) / 2;

               return Math.Sqrt(s *(s-ab) * (s-ac) * (s-bc));
            }
            private double Oldal(Pont a, Pont b)
            {
                double ad = b.X - a.X;
                double bd = b.Y - a.Y;
                return Math.Sqrt((ad * ad) + (bd * bd));
            }
            public bool Derekszogu()
            {
                double ac = Oldal(A, C);
                double ab = Oldal(A, B);
                double bc = Oldal(B, C);

                if (ac > ab && ac > bc)
                {
                    return ac == Math.Sqrt((ab*ab)+ (bc * bc));
                }
                else if (ab > ac && ab > bc)
                {
                    return ab == Math.Sqrt((ac * ac) + (bc * bc));
                }
                else
                {
                    return bc == Math.Sqrt((ac * ac) + (ab * ab));
                }
            }
            public bool Szabalyos()
            {
                double ac = Oldal(A, C);
                double ab = Oldal(A, B);
                double bc = Oldal(B, C);

                return ac == ab && ac == bc;
            }
        }       
        static void Main(string[] args)
        {
            
        }
    }
}
