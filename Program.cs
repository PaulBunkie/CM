using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace CryptoMonitor
{
    internal static class Program
    {

        // Уникальное имя мьютекса для вашего приложения(можно использовать GUID)
        private static Mutex mutex = new Mutex(true, "{CryptoMonitor-Unique-Mutex-Key-999}");

        // Регистрируем уникальное системное сообщение Windows
        //public static readonly int WM_SHOWME = RegisterWindowMessage("WM_SHOWME_CRYPTO_MONITOR");

        // Импортируем функции Win32 API для управления чужими окнами
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
       private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9; // Константа для восстановления свернутого окна


        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

             //Проверяем, запущен ли уже этот мьютекс
            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
                // Если приложение запущено впервые, инициализируем UI как обычно
                ApplicationConfiguration.Initialize();
                Application.Run(new MainForm());

                // Освобождаем мьютекс при закрытии
                mutex.ReleaseMutex();
            }
             else
            {
                // Если мьютекс уже занят — это повторный запуск
                ActivateFirstInstance();

                // Повторный запуск: рассылаем сообщение всем окнам в системе
                // Его поймает только наша первая копия
                //PostMessage((IntPtr)0xffff, WM_SHOWME, IntPtr.Zero, IntPtr.Zero); // 0xffff = HWND_BROADCAST
            }
        }

         private static void ActivateFirstInstance()
         {
             Process current = Process.GetCurrentProcess();
             foreach (Process process in Process.GetProcessesByName(current.ProcessName))
             {
                 // Ищем процесс с таким же именем, но другим ID (первую копию)
                 if (process.Id != current.Id)
                 {
                     IntPtr handle = process.MainWindowHandle;
                     if (handle != IntPtr.Zero)
                     {
                         // На случай, если окно свернуто в панель задач — восстанавливаем его
                         ShowWindow(handle, SW_RESTORE);
                         // Выводим окно на передний план перед пользователем
                         SetForegroundWindow(handle);
                     }
                     break;
                 }
             }
         }
    }
}