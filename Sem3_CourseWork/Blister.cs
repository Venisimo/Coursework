namespace Sem3_CourseWork
{
    public class Blister : IStorageUnit
    {
        public decimal Quantity { get; set; }
        public UnitType Unit { get; set; }

        public Blister(decimal quantity, UnitType unit)
        { 
            Quantity = quantity;
            Unit = unit;
        }
    }
}
