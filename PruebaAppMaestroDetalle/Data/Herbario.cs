using Dapper;
using Microsoft.Data.Sqlite;
using PruebaAppMaestroDetalle.Models;

namespace PruebaAppMaestroDetalle.Data
{
    public class Herbario
    {
        private readonly SqliteConnection _conexion;

        public Herbario(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd);

            _conexion = new SqliteConnection($"Data Source={rutaBdd}");
            _conexion.Open();
            _conexion.Execute("PRAGMA foreign_keys = ON;");

            string sqlExpedicion = @"CREATE TABLE IF NOT EXISTS Expedicion (
                                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        TituloRuta TEXT,
                                        ZonaEcologica TEXT,
                                        Fecha TEXT
                                    );";
            _conexion.Execute(sqlExpedicion);

            string sqlEspecimen = @"CREATE TABLE IF NOT EXISTS Especimen (
                                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        NombreComun TEXT,
                                        NombreCientifico TEXT,
                                        FamiliaBotanica TEXT,
                                        Altitud REAL,
                                        Estado TEXT,
                                        Descripcion TEXT,
                                        ExpedicionId INTEGER NOT NULL DEFAULT 0,
                                        FOREIGN KEY (ExpedicionId) REFERENCES Expedicion(Id) ON DELETE CASCADE
                                    );";
            _conexion.Execute(sqlEspecimen);

            var columnas = _conexion.Query<string>("SELECT name FROM pragma_table_info('Especimen')").AsList();
            if (!columnas.Contains("ExpedicionId"))
            {
                _conexion.Execute("ALTER TABLE Especimen ADD COLUMN ExpedicionId INTEGER NOT NULL DEFAULT 0;");
            }
        }

        public Especimen InsertarEspecimen(Especimen especimen)
        {
            string sql = @"INSERT INTO Especimen (NombreComun, NombreCientifico, FamiliaBotanica, Altitud, Estado, Descripcion, ExpedicionId)
                           VALUES (@NombreComun, @NombreCientifico, @FamiliaBotanica, @Altitud, @Estado, @Descripcion, @ExpedicionId);
                           SELECT last_insert_rowid();";
            especimen.Id = _conexion.ExecuteScalar<int>(sql, especimen);
            return especimen;
        }

        public List<Especimen> ObtenerTodosEspecimenes()
        {
            string sql = "SELECT * FROM Especimen ORDER BY Id;";
            return _conexion.Query<Especimen>(sql).AsList();
        }

        public List<Especimen> ObtenerEspecimenesPorExpedicion(int expedicionId)
        {
            string sql = "SELECT * FROM Especimen WHERE ExpedicionId = @ExpedicionId ORDER BY Id;";
            return _conexion.Query<Especimen>(sql, new { ExpedicionId = expedicionId }).AsList();
        }

        public Especimen? ObtenerEspecimenPorId(int id)
        {
            string sql = "SELECT * FROM Especimen WHERE Id = @Id;";
            return _conexion.QueryFirstOrDefault<Especimen>(sql, new { Id = id });
        }

        public bool ActualizarEspecimen(Especimen especimen)
        {
            string sql = @"UPDATE Especimen
                           SET NombreComun = @NombreComun,
                               NombreCientifico = @NombreCientifico,
                               FamiliaBotanica = @FamiliaBotanica,
                               Altitud = @Altitud,
                               Estado = @Estado,
                               Descripcion = @Descripcion,
                               ExpedicionId = @ExpedicionId
                           WHERE Id = @Id;";
            return _conexion.Execute(sql, especimen) > 0;
        }

        public bool EliminarEspecimen(int id)
        {
            string sql = "DELETE FROM Especimen WHERE Id = @Id;";
            return _conexion.Execute(sql, new { Id = id }) > 0;
        }

        public Expedicion InsertarExpedicion(Expedicion expedicion)
        {
            string sql = @"INSERT INTO Expedicion (TituloRuta, ZonaEcologica, Fecha)
                           VALUES (@TituloRuta, @ZonaEcologica, @Fecha);
                           SELECT last_insert_rowid();";
            expedicion.Id = _conexion.ExecuteScalar<int>(sql, expedicion);
            return expedicion;
        }

        public List<Expedicion> ObtenerTodasExpediciones()
        {
            string sql = "SELECT * FROM Expedicion ORDER BY Id;";
            return _conexion.Query<Expedicion>(sql).AsList();
        }

        public Expedicion? ObtenerExpedicionPorId(int id)
        {
            string sql = "SELECT * FROM Expedicion WHERE Id = @Id;";
            return _conexion.QueryFirstOrDefault<Expedicion>(sql, new { Id = id });
        }

        public bool ActualizarExpedicion(Expedicion expedicion)
        {
            string sql = @"UPDATE Expedicion
                           SET TituloRuta = @TituloRuta,
                               ZonaEcologica = @ZonaEcologica,
                               Fecha = @Fecha
                           WHERE Id = @Id;";
            return _conexion.Execute(sql, expedicion) > 0;
        }

        public bool EliminarExpedicion(int id)
        {
            string sql = "DELETE FROM Expedicion WHERE Id = @Id;";
            return _conexion.Execute(sql, new { Id = id }) > 0;
        }
    }
}
