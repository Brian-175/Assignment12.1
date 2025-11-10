class Program
{
    static void Main(string [] args)
    {

        string ransomeNote = "aac";
        string magazine = "aab";

        Console.WriteLine(RanMag(magazine, ransomeNote));

    }

    public static bool RanMag(string x, string y)
    {
        Dictionary<char, int> lookUp = new Dictionary<char, int>();

        foreach (char c in x)
        {
            if (lookUp.ContainsKey(c))
            {
                lookUp[c]++;

            }
            else
            {
                lookUp.Add(c, 1);
            }
        }

        foreach (char c in y)
        {
            if (!lookUp.ContainsKey(c) || lookUp[c] < 1)
            {
                return false;
            }
            lookUp[c]--;
        }

        return true;
    }
}




