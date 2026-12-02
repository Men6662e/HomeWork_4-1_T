using System; // Список библиотек using (System для вывода в консоль) они не нужны так как этот код top-level statements

namespace HomeWork_4_1__T // Название проэкта но вместо () идёт __
{
    public class Cache<T> where T : class // Задание 2: Кэш, где T обязан быть только ссылочным типом (классом)
    {
        private T? _storedItem; // // Хранилище для элемента. Знак ? разрешает хранить внутри null

        public void Store(T item) => _storedItem = item; // Метод для сохранения элемента в кэш

        public T? GetItem() => _storedItem; // Метод для взятия элемента из кэша (может вернуть null)
    }

    public struct Vector<T> where T : struct // Задание 3: Структура Вектор, где T обязан быть только типом-значением (числом, struct)
    {
        public T X; // Координата X общего типа T
        public T Y; // Координата Y общего типа T

        public Vector(T x, T y) // Конструктор вектора: принимает на входе x и y, и записывает их в поля выше
        {
            X = x; // X приобразовывается в x
            Y = y; // Y приобразовывается в y
        }
    }

    public class Utility // Класс-помощник для запуска методов с ограничениями
    {
        public T CreateInstance<T>() where T : new() // Задание 1: Метод создает новый объект T.
                                                     // Ограничение new() разрешает вызывать "new T()"
        {
            return new T(); // Создаем и возвращаем чистый объект типа T
        }

        public void ResetAndClean<T>(T item) where T : class, IDisposable, new() // Задание 4: Метод принимает объект, чистит его и делает новый.
                                                                                 // class — только ссылки, IDisposable — дает вызвать .Dispose(),
                                                                                 // new() — дает сделать "new T()"
        {
            item.Dispose(); // Вызываем очистку у переданного объекта
            T newItem = new T(); // Создаем новый пустой объект взамен старого
            Console.WriteLine($"[Utility] Объект {typeof(T).Name} очищен и пересоздан"); // Пишем отчёт
        }
    }
}