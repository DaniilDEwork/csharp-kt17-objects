using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Drawing;

class FileReader : IDisposable
{
    private StreamReader reader;
    private bool disposed = false;

    public FileReader(string path)
    {
        reader = new StreamReader(path);
    }

    public string ReadAll()
    {
        return reader.ReadToEnd();
    }

    public void Dispose()
    {
        if (!disposed)
        {
            if (reader != null)
                reader.Dispose();

            disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}

class DatabaseConnection : IDisposable
{
    private SqlConnection connection;
    private bool disposed = false;

    public DatabaseConnection(string connectionString)
    {
        connection = new SqlConnection(connectionString);
    }

    public void Open()
    {
        connection.Open();
    }

    public object ExecuteScalar(string query)
    {
        SqlCommand command = new SqlCommand(query, connection);
        return command.ExecuteScalar();
    }

    public void Dispose()
    {
        if (!disposed)
        {
            if (connection != null)
                connection.Dispose();

            disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}

class BitmapImage : IDisposable
{
    private Bitmap bitmap;
    private bool disposed = false;

    public void Load(string path)
    {
        bitmap = new Bitmap(path);
    }

    public void Create(int width, int height)
    {
        bitmap = new Bitmap(width, height);
    }

    public void Save(string path)
    {
        bitmap.Save(path);
    }

    public void Dispose()
    {
        if (!disposed)
        {
            if (bitmap != null)
                bitmap.Dispose();

            disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}

class MainClass
{
    static void Main()
    {
        Console.WriteLine("1. FileReader");
        File.WriteAllText("text.txt", "Пример текста из файла.");

        using (FileReader fileReader = new FileReader("text.txt"))
        {
            string text = fileReader.ReadAll();
            Console.WriteLine(text);
        }

        Console.WriteLine();
        Console.WriteLine("2. DatabaseConnection");

        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;";

        try
        {
            using (DatabaseConnection db = new DatabaseConnection(connectionString))
            {
                db.Open();
                object result = db.ExecuteScalar("SELECT GETDATE()");
                Console.WriteLine("Результат запроса: " + result);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Подключение к базе данных не выполнено, потому что локальная БД SQL Server не установлена или недоступна.");
        }

        Console.WriteLine();
        Console.WriteLine("3. BitmapImage");

        using (BitmapImage image = new BitmapImage())
        {
            image.Create(100, 100);
            image.Save("image.bmp");
            Console.WriteLine("Файл image.bmp сохранен");
        }

        Console.ReadLine();
    }
}