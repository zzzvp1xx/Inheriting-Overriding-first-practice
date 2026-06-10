namespace Exercise_4___The_Kids_Are_Alright
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kid kid = new Kid();

            kid.PrintMessage();

            DisobedientKid dis = new DisobedientKid();
            dis.PrintMessage();

            FriendlyKid kd = new FriendlyKid();
            kd.PrintMessage();
        }
    }
}
