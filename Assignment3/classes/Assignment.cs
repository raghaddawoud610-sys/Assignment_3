using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3.classes
{
    public class Assignment
    {
        public Dictionary<char, int> CalculateRepeatedChar(String input)
        {
            Dictionary<char, int> dic = new Dictionary<char, int>();
            foreach (var item in input)
            {
                if (dic.ContainsKey(item))
                {
                    dic[item]++;

                }
                else
                {
                    dic[item] = 1;
                }
            }
            return dic;
        }
    }
}
