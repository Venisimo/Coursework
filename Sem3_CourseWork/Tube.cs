using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem3_CourseWork
{
    public class Tube : IStorageUnit
    {
        public decimal Quantity { get; }
        public UnitType Unit { get; }
    }
}
