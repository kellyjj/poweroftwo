namespace powermechs
{
    public class MechsCls
    {
        public List<int> Dothedouble(List<int> ta)
        {
            List<int> dbl = new List<int>();
            dbl = ta;
            int p = 0;
            int carry = 0;

            for (int x = 0; x < dbl.Count; x++)
            {
                p = dbl[x] * 2 + carry;
                dbl[x] = p % 10;

                carry = p / 10;
            }

            while (carry > 0)
            {
                dbl.Add(carry % 10);
                carry = carry / 10;
            }
            return dbl;
        }

        public List<int> DotheSplit(List<int> ta)
        {
            List<int> dbl = new List<int>();
            List<int> newlist = new List<int>();
            dbl = ta;
            dbl.Reverse();

            int p = 0;
            int ten = 0;
            int one = 0;

            for (int x = dbl.Count - 1; x >= 0; x--)
            {
                p = dbl[x];

                ten = p / 10 + ten;
                one = p % 10;
                dbl[x] = one;
                newlist.Add(p % 10);

            }

            // while (ten > 0)
            // {

            //     dbl.Add(ten % 10);
            //     ten = ten / 10;
            // }

            return newlist;
        }

        public void WriteTheNumber(List<int> ls)
        {
            Console.WriteLine("---------------------");
            ls.Reverse();
            foreach (int a in ls)
            {
                Console.Write(a.ToString());
            }
            Console.WriteLine(" ");
        }

    }
}