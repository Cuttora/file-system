using System;
using System.IO;
using System.Xml.Linq;

class test
{
    //const string SettingsFileName = "Settings.cfg";

    //static void Main()
    //{
    //    // Пишем
    //    WriteValues();
    //    // Считываем
    //    ReadValues();
    //}

    //static void WriteValues()
    //{
    //    // Создаем объект BinaryWriter и указываем, куда будет направлен поток данных
    //    using (BinaryWriter writer = new BinaryWriter(File.Open(SettingsFileName, FileMode.Create)))
    //    {
    //        // Записываем данные в разном формате
    //        writer.Write(20.666F);
    //        writer.Write("Тестовая строка");
    //        writer.Write(55);
    //        writer.Write(false);
    //    }
    //}

    //static void ReadValues()
    //{
    //    float FloatValue;
    //    string StringValue;
    //    int IntValue;
    //    bool BooleanValue;

    //    if (File.Exists(SettingsFileName))
    //    {
    //        // Создаем объект BinaryReader и инициализируем его возвратом метода File.Open.
    //        using (BinaryReader reader = new BinaryReader(File.Open(SettingsFileName, FileMode.Open)))
    //        {
    //            // Применяем специализированные методы Read для считывания соответствующего типа данных
    //            FloatValue = reader.ReadSingle();
    //            StringValue = reader.ReadString();
    //            IntValue = reader.ReadInt32();
    //            BooleanValue = reader.ReadBoolean();
    //        }

    //        Console.WriteLine("Из файла считано:");

    //        Console.WriteLine("Дробь: " + FloatValue);
    //        Console.WriteLine("Строка: " + StringValue);
    //        Console.WriteLine("Целое: " + IntValue);
    //        Console.WriteLine("Булево значение: " + BooleanValue);
    //    }
    //}
    static void WriteValues()
    {
        using (BinaryWriter writer = new BinaryWriter(File.Open("C:\\Users\\ANIMESHNIK\\Desktop\\BinaryFile.bin", FileMode.Open)))
            writer.Write($"Файл изменен {DateTime.Now} на компьютере c ОС {Environment.OSVersion}");
    }
    static void ReadValues()
    {
        string StringValue;

        if (File.Exists("C:\\Users\\ANIMESHNIK\\Desktop\\BinaryFile.bin"))
        {
            using (BinaryReader reader = new BinaryReader(File.Open("C:\\Users\\ANIMESHNIK\\Desktop\\BinaryFile.bin", FileMode.Open)))
            {
                StringValue = reader.ReadString();
            }

            Console.WriteLine(StringValue);
        }
    }
    static void Main()
    {
        WriteValues();
        ReadValues();
    }
}