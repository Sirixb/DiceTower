
namespace DiceTowerNew
{
    public struct DiePairInfo
    {
        public int Index { get; set; }
        public int? Value { get; set;}

        public int? ElementMultiplier { get; set; }

        public DiePairInfo(int index, int? value, int? elementMultiplier)
        {
            Index = index;
            Value = value;
            ElementMultiplier = elementMultiplier;
        }

        public DiePairInfo(int index, int value, int? elementMultiplier)
        {
            Index = index;
            Value = value;
            ElementMultiplier = elementMultiplier;
        }
    }
}