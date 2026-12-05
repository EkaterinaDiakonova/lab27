// using System.IO;
// using System;
// using System.Text.Json;
// using System.Text.Encodings.Web;

// class Program
// {
//     static void Main()
//     {
//         Student student = new Student
//         {
//             Name = "Екатерина",
//             Group = "ИСП-251",
//             Score = 80,
//             Course = 2
//         };

//         JsonSerializerOptions options = new JsonSerializerOptions
//         {
//             WriteIndented = true,
//             Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
//         };

//         string json = JsonSerializer.Serialize(student, options);

//         File.WriteAllText("student.json", json);
//         Console.WriteLine("Данные сохранены в student.json");
//     }
// }

// class Student
// {
//     public string Name { get; set; } = "";
//     public string Group { get; set; } = "";
//     public int Score { get; set; }
//     public int Course { get; set; }
// }

// using System;
// using System.IO;
// using System.Text.Json;

// class Program
// {
//     static void Main()
//     {
//         string json = File.ReadAllText("student.json");

//         Student? student = JsonSerializer.Deserialize<Student>(json);

//         if (student != null)
//         {
//             Console.WriteLine($"Имя: {student.Name}");
//             Console.WriteLine($"Группа: {student.Group}");
//             Console.WriteLine($"Баллы: {student.Score}");
//         }
//         else
//         {
//             Console.WriteLine("В файле нет объекта студента.");
//         }
//     }
// }

// class Student
// {
//     public string Name { get; set; } = "";
//     public string Group { get; set; } = "";
//     public int Score { get; set; }
// }

// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Text.Json;
// using System.Text.Encodings.Web;

// class Program
// {
//     static void Main()
//     {
//         List<Student> students = new List<Student>
//         {
//             new Student { Name = "Анна", Group = "ИС-21", Score = 90 },
//             new Student { Name = "Иван", Group = "ИС-21", Score = 75 },
//             new Student { Name = "Олег", Group = "ИС-22", Score = 82 }
//         };
//         students.Add(new Student { Name = "Мария", Group = "ИС-23", Score = 55 });
//         students.Add(new Student { Name = "Соня", Group = "ИС-25", Score = 100 });
        
//         JsonSerializerOptions options = new JsonSerializerOptions
//         {
//             WriteIndented = true,
//             Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
//         };

//         string json = JsonSerializer.Serialize(students, options);

//         File.WriteAllText("students.json", json);

//         Console.WriteLine("Список студентов сохранён.");
//         Console.WriteLine(json);
//     }
// }

// class Student
// {
//     public string Name { get; set; } = "";
//     public string Group { get; set; } = "";
//     public int Score { get; set; }
// }

// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Text.Json;

// class Program
// {
//     static void Main()
//     {
//         string json = File.ReadAllText("students.json");

//         List<Student>? students =
//             JsonSerializer.Deserialize<List<Student>>(json);

//         if (students == null)
//         {
//             Console.WriteLine("Список не найден в JSON.");
//             return;
//         }

//         Console.WriteLine($"Количество студентов: {students.Count}");

//         foreach (Student student in students)
//         {
//             Console.WriteLine(
//                 $"{student.Name} | {student.Group} | {student.Score}"
//             );
//         }
//     }
// }

// class Student
// {
//     public string Name { get; set; } = "";
//     public string Group { get; set; } = "";
//     public int Score { get; set; }
// }

// using System;
// using System.IO;
// using System.Text.Json;

// class Program
// {
//     static void Main()
//     {
//         string path = "student.json";

//         try
//         {
//             string json = File.ReadAllText(path);

//             Student? student = JsonSerializer.Deserialize<Student>(json);

//             if (student == null)
//             {
//                 Console.WriteLine("В файле нет объекта студента.");
//                 return;
//             }

//             Console.WriteLine($"Имя: {student.Name}");
//             Console.WriteLine($"Группа: {student.Group}");
//             Console.WriteLine($"Баллы: {student.Score}");
//         }
//         catch (FileNotFoundException)
//         {
//             Console.WriteLine("Ошибка: файл не найден.");
//         }
//         catch (JsonException)
//         {
//             Console.WriteLine("Ошибка: JSON имеет неверный формат.");
//         }
//         catch (IOException)
//         {
//             Console.WriteLine("Ошибка чтения файла.");
//         }
//     }
// }

// class Student
// {
//     public string Name { get; set; } = "";
//     public string Group { get; set; } = "";
//     public int Score { get; set; }
// }

// using System;
// using System.IO;
// using System.Text.Json;
// using System.Text.Encodings.Web;

// class Program
// {
//     static void Main()
//     {
//         Book myBook = new Book
//         {
//             Title = "Война и мир",
//             Author = "Лев Толстой",
//             Year = 1869
//         };

//         JsonSerializerOptions options = new JsonSerializerOptions
//         {
//             WriteIndented = true,
//             Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
//         };

//         string json = JsonSerializer.Serialize(myBook, options);

//         File.WriteAllText("book.json", json);

//         Console.WriteLine("Информация о книге сохранена в book.json:");
//         Console.WriteLine(json);
//     }
// }
// class Book
// {
//     public string Title { get; set; } = "";
//     public string Author { get; set; } = "";
//     public int Year { get; set; }
// }

// using System;
// using System.IO;
// using System.Text.Json;
// using System.Text.Encodings.Web;

// class Program
// {
//     static void Main()
//     {
//         City myCity = new City
//         {
//             Name = "Москва",
//             Country = "Россия",
//             Population = 13000000
//         };

//         JsonSerializerOptions options = new JsonSerializerOptions
//         {
//             WriteIndented = true,
//             Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
//         };

//         string json = JsonSerializer.Serialize(myCity, options);
//         File.WriteAllText("city.json", json);
//         Console.WriteLine("Объект города сохранен в city.json\n");

//         string readJson = File.ReadAllText("city.json");

//         City? restoredCity = JsonSerializer.Deserialize<City>(readJson);

//         if (restoredCity != null)
//         {
//             Console.WriteLine("Данные города:");
//             Console.WriteLine($"Название: {restoredCity.Name}");
//             Console.WriteLine($"Страна: {restoredCity.Country}");
//             Console.WriteLine($"Население: {restoredCity.Population} чел.");
//         }
//     }
// }

// class City
// {
//     public string Name { get; set; } = "";
//     public string Country { get; set; } = "";
//     public int Population { get; set; }
// }