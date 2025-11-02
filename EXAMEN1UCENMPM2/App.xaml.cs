using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using EXAMEN1UCENMPM2.Data;
using System.IO;
using Microsoft.Maui.Storage;
using EXAMEN1UCENMPM2.Views;


namespace EXAMEN1UCENMPM2
{
    public partial class App : Application
    {
        static Database database;


        public static Database Database
        {
            get
            {
                if (database == null)
                {
                    var dbPath = Path.Combine(FileSystem.AppDataDirectory, "empleados.db3");
                    database = new Database(dbPath);
                }
                return database;
            }
        }


        public App()
        {
            InitializeComponent();


            MainPage = new NavigationPage(new PageListEmpleados(Database));
        }
    }
}