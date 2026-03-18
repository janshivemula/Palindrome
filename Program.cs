

namespace Palindrome_String
{
    class PalindromeString
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the String : ");
            string st = Console.ReadLine();
            string reverse = "";
             
            for(int i = st.Length-1;i >= 0; i--)
            {
                reverse = reverse + st[i];
            }
            if(st == reverse)
            {
                Console.WriteLine($"The given string {st} is Palindrome");
            }
            else
            {
                Console.WriteLine($"The given string {st} is not a Palindrome");
            }
        }
    }
}
