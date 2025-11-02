using System;
using SQLite;


namespace EXAMEN1UCENMPM2.Models
{
    public class Empleado
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }


        public string Nombre { get; set; }


        public DateTime Fecha_ingreso { get; set; }


        public string Puesto { get; set; }


        public string Correo { get; set; }


        public string Foto { get; set; }
    }
}