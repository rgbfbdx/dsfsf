using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

class Program
{
    static int totalFiles = 0;
    static int processedFiles = 0;

    static async Task Main()
    {
        string folderPath = @"C:\Test"; // 🔴 змінити шлях

        var stopwatch = Stopwatch.StartNew();

        string[] files = Directory.GetFiles(folderPath, "*.txt", SearchOption.AllDirectories);
        totalFiles = files.Length;

        Console.WriteLine($"Знайдено файлів: {totalFiles}");

        ManualResetEvent doneEvent = new ManualResetEvent(false);

        int remaining = totalFiles;

        foreach (var file in files)
        {
            ThreadPool.QueueUserWorkItem(async _ =>
            {
                Console.WriteLine($"Почато шифрування: {file}");

                string content = File.ReadAllText(file);
                string encrypted = Encrypt(content);

                string newPath = file + ".enc";

                await File.WriteAllTextAsync(newPath, encrypted);

                Interlocked.Increment(ref processedFiles);

                if (Interlocked.Decrement(ref remaining) == 0)
                {
                    doneEvent.Set();
                }
            });
        }

        doneEvent.WaitOne();

        stopwatch.Stop();

        Console.WriteLine("\n=== Статистика ===");
        Console.WriteLine($"Оброблено файлів: {processedFiles}");
        Console.WriteLine($"Час: {stopwatch.ElapsedMilliseconds} мс");

        Console.ReadLine();
    }

    static string Encrypt(string input)
    {
        char[] buffer = input.ToCharArray();

        for (int i = 0; i < buffer.Length; i++)
        {
            buffer[i] = (char)(buffer[i] + 3); // простий шифр (Caesar)
        }

        return new string(buffer);
    }
}


using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;

public partial class Form1 : Form
{
    int totalFiles = 0;
    int processedFiles = 0;
    int remaining;

    Stopwatch stopwatch = new Stopwatch();

    public Form1()
    {
        InitializeComponent();
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        string folderPath = textBoxPath.Text;

        var files = Directory.GetFiles(folderPath, "*.txt", SearchOption.AllDirectories);

        totalFiles = files.Length;
        remaining = totalFiles;
        processedFiles = 0;

        listBoxLog.Items.Clear();

        stopwatch.Restart();

        foreach (var file in files)
        {
            ThreadPool.QueueUserWorkItem(async _ =>
            {
                Invoke(() =>
                {
                    listBoxLog.Items.Add($"Почато: {file}");
                });

                string content = File.ReadAllText(file);
                string encrypted = Encrypt(content);

                string newPath = file + ".enc";

                await File.WriteAllTextAsync(newPath, encrypted);

                Interlocked.Increment(ref processedFiles);

                if (Interlocked.Decrement(ref remaining) == 0)
                {
                    stopwatch.Stop();

                    Invoke(() =>
                    {
                        labelStatus.Text =
                            $"Файлів: {processedFiles}, Час: {stopwatch.ElapsedMilliseconds} мс";
                    });
                }
            });
        }
    }

    string Encrypt(string input)
    {
        char[] buffer = input.ToCharArray();

        for (int i = 0; i < buffer.Length; i++)
        {
            buffer[i] = (char)(buffer[i] + 3);
        }

        return new string(buffer);
    }
}