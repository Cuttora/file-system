using System.IO;
using System.Linq;
using System;

namespace file_system
{
    
    public class Folder
    {
        public List<string> Files { get; set; } = new List<string>();
    }
    class Drive
    {
        public string DiskName { get; }
        public long Сapacity { get; }
        public long FreeSpace { get; }

        public Drive(string diskName, long сapacity, long freeSpace)
        {
            DiskName = diskName;
            Сapacity = сapacity;
            FreeSpace = freeSpace;
        }

        Dictionary<string, Folder> Folders = new Dictionary<string, Folder>();
        public void CreateFolder(string name)
        {
            Folders.Add(name, new Folder());
        }

    }




        internal class Program
    {
        public static FileInfo configFile = new FileInfo(@"SystemConfig.txt");
        static void GetCatalogs()
        {
            string dirName = "C:\\"; // Прописываем путь к корневой директории MacOS (для Windows скорее всего тут будет "C:\\")
            if (Directory.Exists(dirName)) // Проверим, что директория существует
            {
                Console.WriteLine("Папки:");
                string[] dirs = Directory.GetDirectories(dirName);  // Получим все директории корневого каталога

                foreach (string d in dirs)
                {
                    // Выведем их все
                    Console.WriteLine(d);

                }
                Console.Write("Кол-во папок: ");
                Console.WriteLine(dirs.Length);

                Console.WriteLine();
                Console.WriteLine("Файлы:");
                string[] files = Directory.GetFiles(dirName);// Получим все файлы корневого каталога

                foreach (string s in files)   // Выведем их все
                    Console.WriteLine(s);
                Console.Write("Кол-во файлов: ");
                Console.WriteLine(files.Length);
            }

            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo("С:\\" );
                if (dirInfo.Exists)
                {
                    Console.WriteLine(dirInfo.GetDirectories().Length + dirInfo.GetFiles().Length);
                }

                DirectoryInfo newDirectory = new DirectoryInfo(@"/newDirectory");
                if (!newDirectory.Exists)
                    newDirectory.Create();

                Console.WriteLine(dirInfo.GetDirectories().Length + dirInfo.GetFiles().Length);
                newDirectory.Delete(true);
            }
            catch(Exception e) 
            {
                Console.WriteLine(e.Message);
            }
        }
        static public void WriteDriveInfo(DriveInfo drive, StreamWriter sw )
        {
            sw.WriteLine($"Название: {drive.Name}");
            sw.WriteLine($"Тип: {drive.DriveType}");
            if (drive.IsReady)
            {
                sw.WriteLine($"Объем: {drive.TotalSize}");
                sw.WriteLine($"Свободно: {drive.TotalFreeSpace}");
                sw.WriteLine($"Метка: {drive.VolumeLabel}");
            }
        }
        static public void WriteFolderInfo(DirectoryInfo[] folders, StreamWriter sw)
        {
            sw.WriteLine();
            sw.WriteLine("Папки: ");
            sw.WriteLine();

            foreach (DirectoryInfo folder in folders)
            {
                try
                {
                    Console.WriteLine(folder.Name + $" - {DirectoryExtension.DirSize(folder)}байт");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    
                }
                

            }

        }

        static public void WriteFileInfo(DirectoryInfo rootFolder, StreamWriter sw)
        {
            sw.WriteLine();
            sw.WriteLine("Файлы: ");
            sw.WriteLine();

            foreach (var file in rootFolder.GetFiles())
            {
                sw.WriteLine(file.Name + $" - {file.Length}байт");
            }
        }
        static void Main(string[] args)
        {
           // получим системные диски
            DriveInfo[] drives = DriveInfo.GetDrives();

            // Пробежимся по дискам и выведем их свойства
            foreach (DriveInfo drive in drives.Where(d => d.DriveType == DriveType.Fixed))
            {   
                DirectoryInfo root = drive.RootDirectory;
                var folders = root.GetDirectories();

                Console.WriteLine($"Сканируем диск {drive.Name}");

                using (StreamWriter sw = configFile.AppendText())
                {
                    WriteDriveInfo(drive, sw);
                    WriteFileInfo(root, sw);
                    WriteFolderInfo(folders, sw);
                }
                Console.WriteLine("Завершено");
                Console.WriteLine("_____________");

            }


        }
       
    }
}
