using ClassBikeLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace TPL_BikeLab_Simple
{
    public class TextFileProcessor
    {
        private readonly List<Bike> _bikes;
        private readonly List<Manufacturer> _manufacturers;
        private readonly object _fileLock = new object();
        private readonly object _sharedDataLock = new object(); // Для синхронизации доступа к sharedData
        private List<string> _sharedData = new List<string>(); // Общие данные для чтения/вывода

        public TextFileProcessor(List<Bike> bikes, List<Manufacturer> manufacturers)
        {
            _bikes = bikes;
            _manufacturers = manufacturers;
        }

        // ==================== ЗАДАНИЕ 1 ====================
        public async Task WriteToTwoFilesAsync()
        {
            Console.WriteLine("=== ЗАДАНИЕ 1: Параллельная запись в два файла ===");
            Console.WriteLine("Две задачи пишут в РАЗНЫЕ файлы, поэтому lock НЕ нужен!\n");

            var bikes1 = _bikes.GetRange(0, Math.Min(5, _bikes.Count));
            var bikes2 = _bikes.Count > 5 ? _bikes.GetRange(5, Math.Min(5, _bikes.Count - 5)) : new List<Bike>();

            var manufacturers1 = _manufacturers.GetRange(0, Math.Min(5, _manufacturers.Count));
            var manufacturers2 = _manufacturers.Count > 5 ?
                _manufacturers.GetRange(5, Math.Min(5, _manufacturers.Count - 5)) :
                new List<Manufacturer>();

            var group1 = new List<object>();
            group1.AddRange(bikes1);
            group1.AddRange(manufacturers1);

            var group2 = new List<object>();
            group2.AddRange(bikes2);
            group2.AddRange(manufacturers2);

            Console.WriteLine($"Группа 1: {group1.Count} объектов -> file1.txt");
            Console.WriteLine($"Группа 2: {group2.Count} объектов -> file2.txt");

            var task1 = Task.Run(() =>
            {
                Console.WriteLine($"[Task1] Запущена в потоке {Thread.CurrentThread.ManagedThreadId}");
                WriteToTextFileWithoutLock(group1, "file1.txt");
            });

            var task2 = Task.Run(() =>
            {
                Console.WriteLine($"[Task2] Запущена в потоке {Thread.CurrentThread.ManagedThreadId}");
                WriteToTextFileWithoutLock(group2, "file2.txt");
            });

            await Task.WhenAll(task1, task2);

            Console.WriteLine("\n✓ Оба файла успешно созданы!");
            Console.WriteLine("  - file1.txt (10 объектов)");
            Console.WriteLine("  - file2.txt (10 объектов)");
        }

        private void WriteToTextFileWithoutLock(List<object> objects, string fileName)
        {
            Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Начало записи в {fileName}");

            try
            {
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    writer.WriteLine($"=== Файл: {fileName} ===");
                    writer.WriteLine($"Время создания: {DateTime.Now:HH:mm:ss.fff}");
                    writer.WriteLine($"Записал поток: {Thread.CurrentThread.ManagedThreadId}");
                    writer.WriteLine($"Количество объектов: {objects.Count}");
                    writer.WriteLine(new string('-', 50));

                    int counter = 1;
                    foreach (var obj in objects)
                    {
                        if (obj is Bike bike)
                        {
                            writer.WriteLine($"{counter}. Bike: {bike.Name}");
                            writer.WriteLine($"   Серийный номер: {bike.SerialNumber}");
                            writer.WriteLine($"   Тип: {bike.BikeType}");
                        }
                        else if (obj is Manufacturer manufacturer)
                        {
                            writer.WriteLine($"{counter}. Manufacturer: {manufacturer.Name}");
                            writer.WriteLine($"   Адрес: {manufacturer.Address}");
                            writer.WriteLine($"   Дочерняя компания: {(GetPrivateField(manufacturer, "IsAChildCompany") == "True" ? "Да" : "Нет")}");
                        }
                        writer.WriteLine();
                        counter++;
                        Thread.Sleep(30);
                    }
                }

                Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Запись в {fileName} завершена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Ошибка при записи {fileName}: {ex.Message}");
            }
        }

        // ==================== ЗАДАНИЕ 2 ====================
        public async Task MergeFilesAsync()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 2: Параллельное чтение и объединение ===");
            Console.WriteLine("Читаем два файла параллельно, записываем в один файл.\n");

            string[] file1Content = null;
            string[] file2Content = null;

            var readTask1 = Task.Run(() =>
            {
                Console.WriteLine($"[ReadTask1] Чтение file1.txt в потоке {Thread.CurrentThread.ManagedThreadId}");
                return ReadTextFile("file1.txt");
            });

            var readTask2 = Task.Run(() =>
            {
                Console.WriteLine($"[ReadTask2] Чтение file2.txt в потоке {Thread.CurrentThread.ManagedThreadId}");
                return ReadTextFile("file2.txt");
            });

            var results = await Task.WhenAll(readTask1, readTask2);
            file1Content = results[0];
            file2Content = results[1];

            Console.WriteLine($"\nПрочитано из file1.txt: {file1Content?.Length ?? 0} строк");
            Console.WriteLine($"Прочитано из file2.txt: {file2Content?.Length ?? 0} строк");

            await Task.Run(() =>
            {
                Console.WriteLine($"[MergeTask] Создание file3.txt в потоке {Thread.CurrentThread.ManagedThreadId}");
                MergeToThirdFile(file1Content, file2Content);
            });

            Console.WriteLine("✓ Файл file3.txt успешно создан!\n");
        }

        private string[] ReadTextFile(string fileName)
        {
            lock (_fileLock)
            {
                Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Чтение файла {fileName}");

                if (!File.Exists(fileName))
                {
                    Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Файл {fileName} не найден!");
                    return Array.Empty<string>();
                }

                return File.ReadAllLines(fileName);
            }
        }

        private void MergeToThirdFile(string[] content1, string[] content2)
        {
            lock (_fileLock)
            {
                Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] Начало создания file3.txt");

                using (StreamWriter writer = new StreamWriter("file3.txt"))
                {
                    writer.WriteLine("=== ОБЪЕДИНЕННЫЙ ФАЙЛ ===");
                    writer.WriteLine($"Время создания: {DateTime.Now:HH:mm:ss.fff}");
                    writer.WriteLine($"Создан потоком: {Thread.CurrentThread.ManagedThreadId}");
                    writer.WriteLine(new string('=', 50));

                    if (content1 != null && content1.Length > 0)
                    {
                        writer.WriteLine("=== Данные из file1.txt ===");
                        foreach (string line in content1)
                        {
                            if (!line.StartsWith("===") && !line.Contains("Время создания") && !line.Contains("Записал поток:"))
                                writer.WriteLine(line);
                        }
                        writer.WriteLine();
                    }

                    if (content2 != null && content2.Length > 0)
                    {
                        writer.WriteLine("=== Данные из file2.txt ===");
                        foreach (string line in content2)
                        {
                            if (!line.StartsWith("===") && !line.Contains("Время создания") && !line.Contains("Записал поток:"))
                                writer.WriteLine(line);
                        }
                    }

                    writer.WriteLine(new string('=', 50));
                    writer.WriteLine($"Всего строк: {(content1?.Length ?? 0) + (content2?.Length ?? 0)}");
                }

                Console.WriteLine($"[Поток {Thread.CurrentThread.ManagedThreadId}] file3.txt создан");
            }
        }

        // ==================== ЗАДАНИЕ 3 ====================
        public async Task ReadAndOutputAsync()
        {
            Console.WriteLine("=== ЗАДАНИЕ 3: Асинхронное чтение и параллельный вывод ===");
            Console.WriteLine("Теперь используем ДВЕ задачи:");
            Console.WriteLine("1. Читает файл и сохраняет в общую переменную");
            Console.WriteLine("2. Читает из общей переменной и выводит на консоль");
            Console.WriteLine("Используем блокировку для синхронизации доступа к переменной\n");

            if (!File.Exists("file3.txt"))
            {
                Console.WriteLine("Файл file3.txt не найден!");
                return;
            }

            // Очищаем общие данные перед началом
            lock (_sharedDataLock)
            {
                _sharedData.Clear();
            }

            // Сигнал о завершении чтения файла
            var readingCompleted = false;

            // ЗАДАЧА 1: Чтение файла и сохранение в общую переменную
            var readTask = Task.Run(async () =>
            {
                Console.WriteLine($"[Чтение файла] Задача запущена в потоке {Thread.CurrentThread.ManagedThreadId}");

                try
                {
                    // Асинхронное чтение файла
                    string[] allLines = await File.ReadAllLinesAsync("file3.txt");
                    Console.WriteLine($"[Чтение файла] Прочитано {allLines.Length} строк");

                    // Записываем строки в общую переменную с блокировкой
                    foreach (string line in allLines)
                    {
                        // Пропускаем служебные строки
                        if (string.IsNullOrWhiteSpace(line) ||
                            line.StartsWith("===") ||
                            line.Contains("Время создания") ||
                            line.Contains("Создан потоком:"))
                            continue;

                        lock (_sharedDataLock)
                        {
                            _sharedData.Add(line);
                        }

                        // Имитируем небольшую задержку при чтении
                        await Task.Delay(30);
                    }

                    Console.WriteLine($"[Чтение файла] Завершено. Сохранено {_sharedData.Count} строк в общую переменную");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Чтение файла] Ошибка: {ex.Message}");
                }
                finally
                {
                    readingCompleted = true;
                    Console.WriteLine($"[Чтение файла] Сигнализируем о завершении чтения");
                }
            });

            // ЗАДАЧА 2: Чтение из общей переменной и вывод на консоль
            var outputTask = Task.Run(async () =>
            {
                Console.WriteLine($"[Вывод на консоль] Задача запущена в потоке {Thread.CurrentThread.ManagedThreadId}");

                int totalOutput = 0;
                var random = new Random();

                // Пока не завершено чтение ИЛИ есть данные в переменной
                while (!readingCompleted || (_sharedData.Count > 0 && totalOutput < _sharedData.Count))
                {
                    string lineToOutput = null;
                    int lineNumber = 0;

                    // Блокируем доступ к общей переменной
                    lock (_sharedDataLock)
                    {
                        if (totalOutput < _sharedData.Count)
                        {
                            lineToOutput = _sharedData[totalOutput];
                            lineNumber = totalOutput + 1;
                            totalOutput++;
                        }
                    }

                    if (lineToOutput != null)
                    {
                        // Имитируем различное время обработки
                        int delay = random.Next(50, 150);
                        await Task.Delay(delay);

                        Console.WriteLine($"[Вывод | Task {Task.CurrentId,-3} | Поток {Thread.CurrentThread.ManagedThreadId,-2}] " +
                                        $"Строка {lineNumber,3}: {lineToOutput}");
                    }
                    else
                    {
                        // Если данных нет, ждем немного
                        await Task.Delay(10);
                    }
                }

                Console.WriteLine($"[Вывод на консоль] Завершено. Выведено {totalOutput} строк");
            });

            // Ждем завершения обеих задач
            Console.WriteLine("\nЗапущены две параллельные задачи:");
            Console.WriteLine("1. Чтение файла -> общая переменная");
            Console.WriteLine("2. Общая переменная -> вывод на консоль");
            Console.WriteLine(new string('-', 60));

            await Task.WhenAll(readTask, outputTask);

            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"✓ Обе задачи завершены! Всего обработано строк: {_sharedData.Count}");

            // Показываем статистику
            lock (_sharedDataLock)
            {
                Console.WriteLine($"Фактически в общей переменной: {_sharedData.Count} строк");
            }
        }

        private string GetPrivateField(object obj, string fieldName)
        {
            try
            {
                var field = obj.GetType().GetProperty(fieldName,
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                return field?.GetValue(obj)?.ToString() ?? "Неизвестно";
            }
            catch
            {
                return "Неизвестно";
            }
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА: TPL (Task Parallel Library)");
            Console.WriteLine(new string('=', 70));
            Console.WriteLine("Задание 3: Две задачи с общей переменной и синхронизацией\n");

            var bikes = new List<Bike>();
            var bikeTypes = Enum.GetValues(typeof(BikeType));
            var random = new Random();

            string[] bikeModels = { "Горный X-Treme", "Городской Classic", "Шоссейный Speed",
                                  "Гибридный Urban", "Электрический E-Bike", "BMX Pro",
                                  "Туристический Tour", "Складной Compact",
                                  "Женский Lady", "Детский Kids" };

            for (int i = 1; i <= 10; i++)
            {
                var bikeType = (BikeType)bikeTypes.GetValue(random.Next(bikeTypes.Length));
                var bike = Bike.Create(
                    id: $"ID-B{i:000}",
                    name: bikeModels[i - 1],
                    serialNumber: $"SN-{DateTime.Now:yyyyMMdd}-{i:0000}",
                    bikeType: bikeType
                );
                bikes.Add(bike);
            }

            var manufacturers = new List<Manufacturer>();
            var cities = new[] { "Москва", "Санкт-Петербург", "Новосибирск", "Екатеринбург", "Казань" };
            var companyNames = new[] { "Велотехника", "БайкПро", "СпортИндустрия", "ВелоМир", "ТрансВелоТрейд" };

            for (int i = 1; i <= 10; i++)
            {
                var manufacturer = Manufacturer.Create(
                    name: $"{companyNames[random.Next(companyNames.Length)]} v{i}.0",
                    address: $"г. {cities[random.Next(cities.Length)]}, ул. Промышленная, {i * 5}",
                    isChildCompany: i % 3 == 0
                );
                manufacturers.Add(manufacturer);
            }

            Console.WriteLine("Сгенерировано объектов:");
            Console.WriteLine($"- Велосипедов: {bikes.Count}");
            Console.WriteLine($"- Производителей: {manufacturers.Count}");
            Console.WriteLine();

            var processor = new TextFileProcessor(bikes, manufacturers);

            try
            {
                // Пропускаем задания 1 и 2 для теста
                Console.WriteLine("Пропускаем задания 1 и 2 (предполагаем, что файлы уже созданы)...");
                Console.WriteLine("Если файлов нет, создайте их сначала выполнив задания 1 и 2.\n");

                // Задание 3 (основное)
                await processor.ReadAndOutputAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }

            Console.WriteLine("\nЛабораторная работа завершена!");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}