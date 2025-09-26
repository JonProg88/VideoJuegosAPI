using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using VideoJuegosAPI.Bussiness.Interfaces;
using VideoJuegosAPI.Models;

namespace VideoJuegosAPI.Bussiness.Implements
{
    public class ImpVideoJuegos : IVideoJuegos
    {
        private readonly string _connectionString;

        public ImpVideoJuegos(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("SqlConnection");
        }
        public async Task<IEnumerable<VideoJuegos>> ObtenerTodos()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<VideoJuegos>(
                "sp_VideoGames_CRUD_API",
                    new
                    {
                        Accion = "R"
                    },
                    commandType : System.Data.CommandType.StoredProcedure
                );
           
        }

        public async Task<VideoJuegos> ObtenerPorId(int Id)
        {

            using var connection = new SqlConnection(_connectionString);

            return await connection.QueryFirstOrDefaultAsync<VideoJuegos>(
                "sp_VideoGames_CRUD_API",
                new { Accion = "I", Id = Id },
                commandType: CommandType.StoredProcedure
                );
        }

        public async Task Crear(VideoJuegos juegos)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                 "sp_VideoGames_CRUD_API",
                 new
                 {
                     Accion = "C",
                     Titulo = juegos.Titulo,
                     AnioLanzamiento = juegos.AnioLanzamiento,
                     Genero = juegos.Genero,
                     Plataforma = juegos.Plataforma,
                     Descripcion = juegos.Descripcion
                 },
                  commandType : CommandType.StoredProcedure
                 
                );
        }

        public async Task Actualizar(VideoJuegos juegos)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                 "sp_VideoGames_CRUD_API",
                 new
                 {
                     Accion = "U",
                     Id = juegos.Id,
                     Titulo = juegos.Titulo,
                     AnioLanzamiento = juegos.AnioLanzamiento,
                     Genero = juegos.Genero,
                     Plataforma = juegos.Plataforma,
                     Descripcion = juegos.Descripcion
                 },
                  commandType: CommandType.StoredProcedure

                );
        }

        public async Task Eliminar(int Id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                 "sp_VideoGames_CRUD_API",
                 new
                  {
                     Accion = 'D',
                     Id = Id,
                     Activo = 0
                 },
                  commandType: CommandType.StoredProcedure
                );
        }



       
    }
}
