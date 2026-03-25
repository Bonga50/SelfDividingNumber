using System;
using System.Collections.Generic;
using System.Text;

namespace SelfDividingNumber
{
    internal class SelfDividinNumSolution
    {
        public IList<int> SelfDividingNumbers(int left, int right)
        {
            List<int> result = new List<int>();
            for (int i = left; i <= right; i++)
            {
                char[] myNum = i.ToString().ToCharArray();
                bool isSelfDividing = true;
                if (myNum.Contains('0'))
                {
                    continue;
                }
                for (int j = 0; j < myNum.Length; j++)
                {
                    int x = Int32.Parse(myNum[j].ToString());
                    if (i % x != 0)
                    {
                        isSelfDividing = false;
                        break;
                    }
                }
                if (isSelfDividing)
                {
                    result.Add(i);
                }
            }
            return result;
        }
    }
}
