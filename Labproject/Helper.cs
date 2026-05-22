using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labproject
{
    internal class Helper
    {
        public static List<T> Deserialize<T>(string filePath)
        {
            StreamReader sr = new StreamReader(filePath);
            string json = sr.ReadToEnd();
            sr.Close();
            List<T> items = JsonConvert.DeserializeObject<List<T>>(json)
                                       ?? new List<T>();
            return items;
        }
        public static void Serialize<T>(List<T> items, string filePath)
        {
            string json = JsonConvert.SerializeObject(items);
            StreamWriter sw = new StreamWriter(filePath);
            sw.WriteLine(json);
            sw.Close();

        }
    }
}
