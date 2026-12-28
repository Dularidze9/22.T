using System;
using System.Collections.Generic;
using System.Text;

namespace Task14.Delegates.Slaving
{
    public class MasterClass
    {
        public List<int> CollectedCottonWeightfForEverySlave { get; set; } = new() { 12, 23, 34, 45, 56, 67, 78, 89, 90
        };
        
        public SlaveClass slaves { get; } = new() { GetTotalWeight
           = (List<int> CollectedCottonWeightfForEverySlave) =>
            {
                int totalWeight = 0;
                foreach (var weight in CollectedCottonWeightfForEverySlave)
                {
                    totalWeight += weight;
                }
                return totalWeight;
            }
        };

        public void PrintTotalCottonWeight()
        {
            int totalWeight = slaves.GetTotalWeight(CollectedCottonWeightfForEverySlave);
            Console.WriteLine($"Total collected cotton weight: {totalWeight}");

        }
    }
}
