using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Release_accounting.db;
using Release_accounting.store;

namespace Release_accounting
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var productsStore = new ProductsStore(); // Инициализируем хранилище изделий
            Db.PreparingDB(productsStore); // Подготавливаем БД

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(productsStore));
        }
    }
}
