using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task1
{
    public static class Filework
    {
        public static void WriteInFile<T>(string fileName_ , List<T> numbers)
        {
            string fileName = $"{fileName_}_{DateTime.Now:yyyyMMdd_HHmmss}.json";

            try
            {
                // Сериализация объекта в JSON
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true ,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                string json = JsonSerializer.Serialize(numbers , options);

                // Сохраняем в файл в той же папке, где запускается приложение
                File.WriteAllText(fileName , json);

            }
            catch (Exception ex)
            {
                //
            }
        }
    }
}
