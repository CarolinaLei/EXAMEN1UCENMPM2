using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using EXAMEN1UCENMPM2.Models;
using EXAMEN1UCENMPM2.Data;
using System.Linq;


namespace EXAMEN1UCENMPM2.Views
{
    public partial class PageListEmpleados : ContentPage
    {
        Database _database;
        public ObservableCollection<Empleado> Empleados { get; set; } = new ObservableCollection<Empleado>();


        public PageListEmpleados(Database database)
        {
            InitializeComponent();
            _database = database;
            BindingContext = this;


            
        }


        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadEmpleados();
        }


        async Task LoadEmpleados()
        {
            Empleados.Clear();
            var list = await _database.GetEmpleadosAsync();
            foreach (var e in list)
                Empleados.Add(e);
        }


        private async void OnAgregarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PageEmpleadoForm(_database));
        }


        
        public async void Refresh() => await LoadEmpleados();
    }
}