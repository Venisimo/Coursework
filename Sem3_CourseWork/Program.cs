using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sem3_CourseWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var manufacturer = new Manufacturer(
                     name: "ПАО ФармСтандарт",
                     amount: 50000,
                     address: new Address("Россия", "Москва", "Ленинградский пр-т", "15"),
                     email: new Email("info@pharm.ru"),
                     _TIN: new TIN("7721581040"),
                     _OGRN: new OGRN("1027700132195"),
                     phone: new Phone("+7", "495", "1234567")
                );

                // Коробка/упаковка — реализация IStorageUnit
                IStorageUnit box = new Blister(
                    quantity: 20,
                    unit: UnitType.Piece
                );

                // Номер Минздрава
                var minHealthNumber = new MinHealthNumber("АБ-123456-СТ-CC");

                var medicine = new Medicine(
                    name: "Ибупрофен",
                    manufactureDate: new DateOnly(2024, 5, 10),
                    expirationDate: new DateOnly(2027, 5, 10),
                    price: 199.99m,
                    category: Category.PainRelief,
                    box: box,
                    minHealthNumber: minHealthNumber,
                    manufacturer: manufacturer
                );
                Console.WriteLine(medicine);
            }
            catch (ArgumentNullException ex) { Console.WriteLine($"Пустое значение: {ex.Message}"); }
            catch (ArgumentException ex) { Console.WriteLine($"Неверное значение: {ex.Message}"); }
            catch (Exception ex) { Console.WriteLine($"Неизвестная ошибка: {ex.Message}"); }
            
        }
    }
}