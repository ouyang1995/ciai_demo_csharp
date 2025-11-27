using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.Utils
{
    public class ListToArray
    {

        public static int[,] ConvertToArray(List<List<int>> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException("Input list cannot be null or empty");
            }

            // 检查所有行的长度是否一致
            int rowCount = list.Count;
            int colCount = list[0].Count;

            for (int i = 1; i < list.Count; i++)
            {
                if (list[i].Count != colCount)
                {
                    throw new ArgumentException($"All rows must have the same length. Row 0 has length {colCount}, but row {i} has length {list[i].Count}");
                }
            }

            // 创建二维数组并复制数据
            int[,] result = new int[rowCount, colCount];

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    result[i, j] = list[i][j];
                }
            }

            return result;
        }
    }
}
