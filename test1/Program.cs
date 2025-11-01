using System;
using System.IO;
using System.Text.Json;
namespace test1
{
    [Serializable] // Атрибут сериализации
    class Pet
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Pet(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
    [Serializable]
    public class Contact
    {
        public string Name { get; set; }
        public long PhoneNumber { get; set; }
        public string Email { get; set; }

        public Contact(string name, long phoneNumber, string email)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
        }
        public void Serialize(BinaryWriter writer)
        {
            writer.Write(Name);
            writer.Write(PhoneNumber);
            writer.Write(Email);
        }

        // Метод для десериализации объекта из бинарного формата
        public static Contact Deserialize(BinaryReader reader)
        {
            string name = reader.ReadString();
            long phoneNumber = reader.ReadInt64();
            string email = reader.ReadString();

            return new Contact(name, phoneNumber, email);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Объект для сериализации
            //var pet = new Pet("Rex", 2);
            //Console.WriteLine("Объект создан");

            //// Сериализация
            //var options = new JsonSerializerOptions { WriteIndented = true };
            //var jsonString = JsonSerializer.Serialize(pet, options);
            //File.WriteAllText("myPets.json", jsonString);
            //Console.WriteLine("Объект сериализован");

            //// Десериализация
            //jsonString = File.ReadAllText("myPets.json");
            //var newPet = JsonSerializer.Deserialize<Pet>(jsonString);
            //Console.WriteLine("Объект десериализован");

            //Console.WriteLine($"Имя: {newPet.Name} --- Возраст: {newPet.Age}");
            //Console.ReadLine();

            var contact = new Contact("Jonh", 65758, "waa3aw@fae.ru");

            using (FileStream fs = new FileStream("contact.bin", FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                contact.Serialize(writer);
            }
            // Десериализация объекта из бинарного файла
            Contact deserializedContact;
            using (FileStream fs = new FileStream("co   ntact.bin", FileMode.Open))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                deserializedContact = Contact.Deserialize(reader);
            }


            Console.WriteLine($"Name: {deserializedContact.Name}, Phone: {deserializedContact.PhoneNumber}, Email: {deserializedContact.Email}");

        }
    }
}
