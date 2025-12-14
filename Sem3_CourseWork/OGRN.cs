using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem3_CourseWork
{
    public class OGRN
    {
        public string Value { get; }

        public string Year { get; }
        public string CodeRegion { get; }
        public string InspectionTax { get; }
        public string OrderNumber { get; }
        public string ControlNumber { get; }

        public OGRN(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(value), "ОГРН не может быть пустым.");

            value = value.Trim();

            // ОГРН юридических лиц — 13 цифр
            if (value.Length != 13)
                throw new ArgumentException("ОГРН должен содержать ровно 13 цифр.");

            if (!value.All(char.IsDigit))
                throw new ArgumentException("ОГРН должен содержать только цифры.");

            Value = value;

            // Разбор на логические части
            Year = value.Substring(0, 2);   // 1–2 символы
            CodeRegion = value.Substring(2, 2);   // 3–4
            InspectionTax = value.Substring(4, 2);   // 5–6
            OrderNumber = value.Substring(6, 5);   // 7–11
            ControlNumber = value.Substring(11, 2);  // 12–13, иногда берут как одну цифру, зависит от формата
        }

        public override string ToString() => Value;
    }
}
