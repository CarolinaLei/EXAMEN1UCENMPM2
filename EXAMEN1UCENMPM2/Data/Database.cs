using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SQLite;
using EXAMEN1UCENMPM2.Models;
using Microsoft.Maui.Storage;


namespace EXAMEN1UCENMPM2.Data
{
    public class Database
    {
        readonly SQLiteAsyncConnection _db;


        public Database(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Empleado>().Wait();
        }


        public Task<List<Empleado>> GetEmpleadosAsync()
        {
            return _db.Table<Empleado>().OrderByDescending(e => e.Id).ToListAsync();
        }


        public Task<int> SaveEmpleadoAsync(Empleado emp)
        {
            if (emp.Id != 0)
                return _db.UpdateAsync(emp);
            else
                return _db.InsertAsync(emp);
        }


        public Task<int> DeleteEmpleadoAsync(Empleado emp)
        {
            return _db.DeleteAsync(emp);
        }
    }
}
