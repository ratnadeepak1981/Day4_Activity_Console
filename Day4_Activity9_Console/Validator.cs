using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Activity9_Console
{
    public class Validator
    {

        public static bool IsPositive(double number)
        {
            if (number < 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static bool IsInRange(int number, int min, int max)
        {
            if ((number >= min) && (number <= max))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsPasswordValid(string password)
        {
            if (password.Length > 8)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
