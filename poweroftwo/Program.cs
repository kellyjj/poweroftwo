using powermechs;

namespace poweroftwo;

class Program
{
    static void Main(string[] args)
    {
        List<int> theanswer = new List<int>();

        try
        {
            theanswer.Add(1);
            string? power = "1";
            Console.WriteLine("Enter Power: ");
            power = Console.ReadLine();
            if (power != null)
            {
                int intpower = 0;
                if (int.TryParse(power, out intpower))
                {

                    MechsCls mc = new MechsCls();
                    Console.WriteLine("the power entered " + intpower.ToString());
                    for (int x = 0; x < intpower; x++)
                    {
                        if ((x % 500) == 0)
                        {
                            Console.WriteLine(x.ToString());
                        }
                        /* double everything */
                            theanswer = mc.Dothedouble(theanswer);
                    }
                    mc.WriteTheNumber(theanswer);
                }
                else
                {
                    Console.WriteLine("Invalid integer entered");
                }
            }
            else
            {
                Console.WriteLine("No power entered");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Critical Error " + ex.Message);
        }
        finally
        {
            Console.WriteLine("All done kelly");
        }
    }

}
