using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using EXAMEN1UCENMPM2.Models;
using EXAMEN1UCENMPM2.Data;
using Microsoft.Maui.ApplicationModel;

namespace EXAMEN1UCENMPM2.Views
{
    public partial class PageEmpleadoForm : ContentPage
    {
        Database _database;
        Empleado _editingEmpleado;
        private string _fotoBase64;

        public PageEmpleadoForm(Database database, Empleado empleado = null)
        {
            InitializeComponent();
            _database = database;
            _editingEmpleado = empleado;

            if (empleado != null)
            {
                EntryNombre.Text = empleado.Nombre;
                DatePickerIngreso.Date = empleado.Fecha_ingreso;
                EntryPuesto.Text = empleado.Puesto;
                EntryCorreo.Text = empleado.Correo;

                if (!string.IsNullOrEmpty(empleado.Foto))
                {
                    _fotoBase64 = empleado.Foto;
                    ImgFoto.Source = ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(empleado.Foto)));
                }
            }
            else
            {
                DatePickerIngreso.Date = DateTime.Now;
            }
        }

        private async void OnTakePhotoClicked(object sender, EventArgs e)
        {
            try
            {
                
                var status = await Permissions.RequestAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permiso denegado", "Se necesita permiso de cámara para tomar fotos.", "OK");
                    return;
                }

                
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlert("Error", "La captura de fotos no está soportada en este dispositivo", "OK");
                    return;
                }

                
                var photoOptions = new MediaPickerOptions
                {
                    Title = "Tomar foto del empleado"
                };

                var result = await MediaPicker.Default.CapturePhotoAsync(photoOptions);

                if (result == null)
                {
                    
                    return;
                }

                
                using var stream = await result.OpenReadAsync();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                var bytes = ms.ToArray();

                
                _fotoBase64 = Convert.ToBase64String(bytes);

                
                ImgFoto.Source = ImageSource.FromStream(() => new MemoryStream(bytes));

                await DisplayAlert("Éxito", "Foto tomada correctamente", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo tomar la foto: {ex.Message}", "OK");
            }
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            try
            {
               
                if (string.IsNullOrWhiteSpace(EntryNombre.Text))
                {
                    await DisplayAlert("Error", "El nombre es obligatorio", "OK");
                    return;
                }

                var emp = _editingEmpleado ?? new Empleado();
                emp.Nombre = EntryNombre.Text?.Trim();
                emp.Fecha_ingreso = DatePickerIngreso.Date;
                emp.Puesto = EntryPuesto.Text?.Trim();
                emp.Correo = EntryCorreo.Text?.Trim();

               
                if (!string.IsNullOrEmpty(_fotoBase64))
                {
                    emp.Foto = _fotoBase64;
                }

                await _database.SaveEmpleadoAsync(emp);
                await DisplayAlert("Éxito", "Empleado guardado correctamente", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al guardar: {ex.Message}", "OK");
            }
        }

        private async void OnCancelarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}