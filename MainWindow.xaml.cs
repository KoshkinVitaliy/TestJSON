using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using System.Text.Json;

namespace TestJSON
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            string jsonContent = File.ReadAllText("C:\\Users\\admin\\source\\repos\\TestJSON\\Авиалинии.json");
            JsonDocument document = JsonDocument.Parse(jsonContent);
            JsonElement root = document.RootElement;

            foreach (JsonElement airline in root.EnumerateArray())
            {
                // Извлекаем значения по ключам
                int id = airline.GetProperty("airline_id").GetInt32();
                string name = airline.GetProperty("name").GetString();
                string code = airline.GetProperty("code").GetString();
                string country = airline.GetProperty("country").GetString();
                string website = airline.GetProperty("website").GetString();

                // contact_phone может быть null, поэтому проверяем
                string phone = airline.GetProperty("contact_phone").GetString(); // если null, вернёт null

                TestTB.Text += $"{id}: {name} ({code}), {country}, сайт: {website}, тел: {phone ?? "нет"} \n";
            }
        }
    }
}
