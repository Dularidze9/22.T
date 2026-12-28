using System;
using System.Collections.Generic;
using System.Text;

namespace Task14.Delegates.Slaving
{
    public class SlaveClass
    {
        public delegate int GetCollectedCottonTotalWeight(List<int> CollectedCottonWeightfForEverySlave);
        public required GetCollectedCottonTotalWeight GetTotalWeight { get; set; }

    }
}
