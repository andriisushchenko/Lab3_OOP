using System.Text.Json;

namespace lab3
{
    public class FileManager
    {
        public List<Item> OpenFile(string filePath)
        {
            if (!File.Exists(filePath)) return new List<Item>();

            string json = File.ReadAllText(filePath);
            return Deserialize(json);
        }

        public void SaveToFile(string filePath, List<Item> items)
        {
            string json = Serialize(items);
            File.WriteAllText(filePath, json);
        }

        private string Serialize(List<Item> items)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(items, options);
        }

        private List<Item> Deserialize(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<List<Item>>(json) ?? new List<Item>();
            }
            catch
            {
                return new List<Item>();
            }
        }
    }
}