namespace Vanocni_Dilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Veselé Vánoce!");
        Console.ResetColor();
        List<string> _darky = new List<string>();
        NacitaniDarku(_darky);
        VypsaniDarku(_darky);
    }

    static void NacitaniDarku(List<string> Darky)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Co Ježíšek nadělí?");
        Console.WriteLine("Pro pokračování stiskni jen enter (prázdný řádek)");
        Console.ResetColor();
        Console.WriteLine();
        int Konec = 0;
        while (Konec == 0)
        {
            string darek = Console.ReadLine();
            if (darek == "0")
            {
                Konec = 1;
            }
            else
            {
                Darky.Add(darek);
            }
        }
    }

    static void VypsaniDarku(List<string> Darky)
    {
        foreach (string darky in Darky)
        {
            Console.WriteLine(darky);
        }
    }
}