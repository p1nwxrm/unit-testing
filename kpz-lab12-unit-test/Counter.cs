using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kpz_lab12_unit_test
{
    public class Counter
    {
        public static int CountInt(string text)
        {
            int count = 0;
            bool inNumber = false;
            bool hasDecimalSeparator = false;

            for (int i = 0; i < text.Length; ++i)
            {
                char c = text[i];

                if (char.IsDigit(c))
                {
                    if (!inNumber)
                    {
                        inNumber = true;
                        hasDecimalSeparator = false;
                    }
                }
                else if (!hasDecimalSeparator && (c == '.' || c == ',') && inNumber && (i + 1 < text.Length) && char.IsDigit(text[i + 1]))
                {
                    hasDecimalSeparator = true;
                }
                else
                {
                    if (inNumber && !hasDecimalSeparator)
                        ++count;

                    inNumber = false;
                }
            }

            // Якщо число було в кінці рядка
            if (inNumber && !hasDecimalSeparator)
                count++;

            return count;
        }
    }
}
