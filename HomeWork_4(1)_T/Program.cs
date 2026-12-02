using System; // Список библиотек using (System для вывода в консоль) они не нужны так как этот код top-level statements

namespace HomeWork_4_1__T // Название проэкта но вместо () идёт __
{
    public class DatabaseConnection : IDisposable // Описываем класс «Подключение к БД»,
                                                  // который обязуется уметь очищаться (IDisposable)
    {
        public DatabaseConnection() => Console.WriteLine("-> Подключение к БД создано"); // Конструктор: срабатывает сам
                                                                                         // при создании объекта и пишет текст в консоль

        public void Dispose() => Console.WriteLine("-> Подключение к БД закрыто и освобождено"); // Метод очистки: вызывается вручную
                                                                                                 // или автоматом для освобождения ресурсов
    }

    public class Program // Создаём точку входа программы то-есть класс
    {
        static void Main() // Метод Main — отсюда компьютер начинает выполнять этот файл
        {
            Console.WriteLine("=== Проверка задания 1 и 4 (Utility) ==="); // Заголовок Utility
            Utility util = new Utility(); // Создаем объект нашего класса-помощника

            DatabaseConnection db = util.CreateInstance<DatabaseConnection>(); // Проверка задания 1: создаем
                                                                               // подключение через обобщенный метод
            util.ResetAndClean(db); // Проверка задания 4: очищаем старый объект и создаем внутри новый

            Console.WriteLine("\n=== Проверка задания 2 (Cache) ==="); // Заголовок Cache
            Cache<string> stringCache = new Cache<string>(); // Создаем кэш для строк (классов)
            Console.WriteLine($"В кэше пусто, результат: {stringCache.GetItem() ?? "null"}"); // Выводим пустой кэш. Если там null,
                                                                                              // оператор ?? выведет слово "null"

            Console.WriteLine("\n=== Проверка задания 3 (Vector) ==="); // Заголовок Vector
            Vector<double> doubleVector = new Vector<double>(10.5, 20.7); // Создаем вектор из чисел (структур)
            Console.WriteLine($"Кординаты  вектора: X = {doubleVector.X}, Y = {doubleVector.Y}"); // Выводим X и Y
        }
    }
}