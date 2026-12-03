using System;
using System.Collections.Generic;
using System.Text;

using Dapper;
using MauiAppUTNSQLITE001.Models;
using Microsoft.Data.Sqlite;

namespace MauiAppUTNSQLITE001.Data
{
    public class Productos
    {
        private SqliteConnection SqliteConnection;

        public Productos(string nombreBdd)
        {
            string rutaBdd = System.IO.Path
                                .Combine(Environment.GetFolderPath(
                                            Environment.SpecialFolder.LocalApplicationData), 
                                            nombreBdd
                                );

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Productos (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Descripcion TEXT NOT NULL,
                            Precio REAL NOT NULL,
                            Stock REAL NOT NULL, 
                            IVA REAL NOT NULL,
                            Clasificacion TEXT NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Producto Insertar(Models.Producto producto)
        {
            string sql = @"INSERT INTO Productos (Nombre, Descripcion, Precio, Stock, IVA, Clasificacion) 
                           VALUES (@Nombre, @Descripcion, @Precio, @Stock, @IVA, @Clasificacion);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, producto);
            producto.Id = nuevoId;
            return producto;
        }

        public List<Producto> Leer()
        {
            string sql = @"SELECT * FROM Productos;";
            return SqliteConnection.Query<Producto>(sql).AsList();
        }

        public Producto LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Productos WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Producto>(sql, new { Id = id });
        }

        public List<Producto> LeerPorClasificacion(string clasificacion)
        {
            string sql = @"SELECT * FROM Productos WHERE Clasificacion LIKE @Clasificacion;";
            return SqliteConnection.Query<Producto>(sql, new { Clasificacion = $"%{clasificacion}%" }).AsList();
        }
       

        public bool Actualizar(Producto producto)
        {
            string sql = @"UPDATE Productos 
                           SET Nombre = @Nombre, 
                               Descripcion = @Descripcion, 
                               Precio = @Precio, 
                               Stock = @Stock, 
                               IVA = @IVA ,
                               Clasificacion = @Clasificacion
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, producto) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Productos WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
