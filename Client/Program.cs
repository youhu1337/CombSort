using System.Text.Json;

var api = new ApiClient("http://localhost:5000");

bool auth = false;

while (true)
{
    if (!auth)
    {
        Console.WriteLine();
        Console.WriteLine("""
================ CombSort Client ================

1 - Регистрация
2 - Вход
0 - Выход

""");

        Console.Write("Ваш выбор: ");
        var cmd = Console.ReadLine();

        Console.WriteLine();

        if (cmd == "0")
            return;

        if (cmd != "1" && cmd != "2")
        {
            Console.WriteLine("❌ Ошибка: некорректный выбор\n");
            continue;
        }

        Console.Write("Имя пользователя: ");
        var username = Console.ReadLine();

        Console.Write("Пароль: ");
        var password = Console.ReadLine();

        Console.WriteLine();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("❌ Ошибка: имя пользователя или пароль не могут быть пустыми\n");
            continue;
        }

        if (cmd == "1")
        {
            auth = await api.Register(username, password);

            if (!auth)
            {
                Console.WriteLine("❌ Ошибка регистрации\n");
                continue;
            }

            Console.WriteLine("✔ Регистрация выполнена успешно");
            Console.WriteLine($"Токен: {api.Token}\n");
        }

        if (cmd == "2")
        {
            auth = await api.Login(username, password);

            if (!auth)
            {
                Console.WriteLine("❌ Ошибка входа: пользователь не найден или пароль неверный\n");
                continue;
            }

            Console.WriteLine("✔ Вход выполнен успешно");
            Console.WriteLine($"Токен: {api.Token}\n");
        }

        continue;
    }

    Console.WriteLine();
    Console.WriteLine("""
================ Главное меню ================

1  - Установить массив вручную
2  - Сгенерировать случайный массив
3  - Получить все массивы
4  - Получить массив по ID
5  - Отсортировать массив
6  - Получить срез массива
7  - Добавить в начало
8  - Добавить в конец
9  - Добавить по индексу
10 - Удалить массив
11 - История запросов
12 - Очистить историю
13 - Сменить пароль
0  - Выход

""");

    Console.Write("Ваш выбор: ");
    var input = Console.ReadLine();

    Console.WriteLine();

    if (!int.TryParse(input, out int c))
    {
        Console.WriteLine("❌ Ошибка: введите число из меню\n");
        continue;
    }

    switch (c)
    {
        case 0:
            return;

        case 1:
        {
            var arr = ReadArraySafe();

            if (arr.Length == 0)
            {
                Console.WriteLine("❌ Ошибка создания массива\n");
                continue;
            }

            var json = await api.CreateArray(arr);

            if (json.StartsWith("ERROR"))
            {
                Console.WriteLine($"❌ {json}\n");
                continue;
            }

            var item = JsonSerializer.Deserialize<ArrayDto>(json);

            Console.WriteLine($"✔ Массив создан успешно");
            Console.WriteLine($"ID массива: {item!.id}\n");

            break;
        }

        case 2:
        {
            int size = ReadIntSafe("Размер массива: ");

            var rnd = new Random();
            var arr = new int[size];

            for (int i = 0; i < size; i++)
                arr[i] = rnd.Next(1, 100);

            var json = await api.CreateArray(arr);

            var item = JsonSerializer.Deserialize<ArrayDto>(json);

            Console.WriteLine();
            Console.WriteLine("✔ Случайный массив создан");
            Console.WriteLine($"ID массива: {item!.id}");
            Console.WriteLine($"Элементы: [{string.Join(" ", arr)}]\n");

            break;
        }

        case 3:
        {
            var json = await api.GetArrays();

            var arrays = JsonSerializer.Deserialize<List<ArrayDto>>(json);

            Console.WriteLine("=== Список массивов ===\n");

            foreach (var x in arrays!)
            {
                Console.WriteLine(
                    $"ID: {x.id} " +
                    $"[{x.values.Replace(",", " ")}]");
            }

            Console.WriteLine();

            break;
        }

        case 4:
        {
            int id = ReadIntSafe("Введите ID массива: ");

            var json = await api.GetArrayById(id);

            if (json.StartsWith("ERROR"))
            {
                Console.WriteLine($"❌ {json}\n");
                continue;
            }

            var arr = JsonSerializer.Deserialize<ArrayDto>(json);

            Console.WriteLine();
            Console.WriteLine(
                $"Массив ID {arr!.id}: " +
                $"[{arr.values.Replace(",", " ")}]\n");

            break;
        }

        case 5:
        {
            int id = ReadIntSafe("Введите ID массива: ");

            var json = await api.Sort(id);

            if (json.StartsWith("ERROR"))
            {
                Console.WriteLine($"❌ {json}\n");
                continue;
            }

            var result = JsonSerializer.Deserialize<SortDto>(json);

            Console.WriteLine();
            Console.WriteLine(
                $"Исходный массив: " +
                $"[{string.Join(" ", result!.original)}]");

            Console.WriteLine(
                $"Отсортированный массив: " +
                $"[{string.Join(" ", result.sorted)}]");

            Console.WriteLine(
                $"Время выполнения: " +
                $"{result.timeMs} мс\n");

            break;
        }

        case 6:
        {
            int id = ReadIntSafe("Введите ID массива: ");
            int start = ReadIntSafe("Начальный индекс: ");
            int end = ReadIntSafe("Конечный индекс: ");

            var slice = await api.Slice(id, start, end);

            Console.WriteLine();
            Console.WriteLine(
                $"Срез массива: " +
                $"{slice.Replace(",", " ")}\n");

            break;
        }

        case 7:
        {
            int id = ReadIntSafe("Введите ID массива: ");
            int value = ReadIntSafe("Введите значение: ");

            var json = await api.PushFront(id, value);

            var arr = JsonSerializer.Deserialize<ArrayDto>(json);

            Console.WriteLine();
            Console.WriteLine(
                $"✔ Обновленный массив: " +
                $"[{arr!.values.Replace(",", " ")}]\n");

            break;
        }

        case 8:
        {
            int id = ReadIntSafe("Введите ID массива: ");
            int value = ReadIntSafe("Введите значение: ");

            var json = await api.PushBack(id, value);

            var arr = JsonSerializer.Deserialize<ArrayDto>(json);

            Console.WriteLine();
            Console.WriteLine(
                $"✔ Обновленный массив: " +
                $"[{arr!.values.Replace(",", " ")}]\n");

            break;
        }

        case 9:
        {
            int id = ReadIntSafe("Введите ID массива: ");
            int index = ReadIntSafe("Введите индекс: ");
            int value = ReadIntSafe("Введите значение: ");

            var json = await api.Insert(id, index, value);

            var arr = JsonSerializer.Deserialize<ArrayDto>(json);

            Console.WriteLine();
            Console.WriteLine(
                $"✔ Обновленный массив: " +
                $"[{arr!.values.Replace(",", " ")}]\n");

            break;
        }

        case 10:
        {
            int id = ReadIntSafe("Введите ID массива: ");

            await api.Delete(id);

            Console.WriteLine("✔ Массив успешно удален\n");

            break;
        }

        case 11:
        {
            var json = await api.GetHistory();

            var history = JsonSerializer.Deserialize<List<HistoryDto>>(json);

            Console.WriteLine("=== История операций ===\n");

            foreach (var x in history!)
            {
                Console.WriteLine(
                    $"{x.id}. {x.action}");
            }

            Console.WriteLine();

            break;
        }

        case 12:
        {
            await api.ClearHistory();

            Console.WriteLine("✔ История успешно очищена\n");

            break;
        }

        case 13:
        {
            Console.Write("Старый пароль: ");
            var oldPass = Console.ReadLine();

            Console.Write("Новый пароль: ");
            var newPass = Console.ReadLine();

            Console.WriteLine();

            if (string.IsNullOrWhiteSpace(oldPass) ||
                string.IsNullOrWhiteSpace(newPass))
            {
                Console.WriteLine("❌ Ошибка: пароль не может быть пустым\n");
                continue;
            }

            var result = await api.ChangePassword(
                oldPass,
                newPass);

            if (result.StartsWith("ERROR"))
            {
                Console.WriteLine($"❌ {result}\n");
                continue;
            }

            Console.WriteLine("✔ Пароль успешно изменен\n");

            break;
        }

        default:
        {
            Console.WriteLine("❌ Ошибка: такого пункта меню не существует\n");
            break;
        }
    }
}

static int ReadIntSafe(string text)
{
    while (true)
    {
        Console.Write(text);

        var input = Console.ReadLine();

        if (int.TryParse(input, out int val))
            return val;

        Console.WriteLine("❌ Ошибка: необходимо ввести число\n");
    }
}

static int[] ReadArraySafe()
{
    Console.Write("Введите элементы массива через пробел: ");

    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        return [];

    try
    {
        return input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();
    }
    catch
    {
        Console.WriteLine("❌ Ошибка: массив содержит некорректные данные\n");
        return [];
    }
}

public class ArrayDto
{
    public int id { get; set; }
    public string values { get; set; } = "";
}

public class SortDto
{
    public int[] original { get; set; } = [];
    public int[] sorted { get; set; } = [];
    public long timeMs { get; set; }
}

public class HistoryDto
{
    public int id { get; set; }
    public string action { get; set; } = "";
}