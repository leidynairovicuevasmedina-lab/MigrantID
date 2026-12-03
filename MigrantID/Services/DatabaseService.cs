
using MigrantID.Models;
using SQLite;

namespace MigrantID.Services;

public static class DatabaseService
{
    private static SQLiteAsyncConnection? _connection;

    private static bool _inicializado;

    public static SQLiteAsyncConnection Connection =>
        _connection ?? throw new InvalidOperationException(
            "Primero debes inicializar la base de datos.");

    public static async Task InicializarAsync()
    {
        if (_inicializado)
        {
            return;
        }

        string ruta = Path.Combine(
            FileSystem.AppDataDirectory,
            "migrantid.db3");

        _connection = new SQLiteAsyncConnection(ruta);

        await _connection.CreateTableAsync<Usuario>();

        await _connection.CreateTableAsync<Documento>();

        await _connection.CreateTableAsync<Verificacion>();

        await _connection.CreateTableAsync<SolicitudOrientacion>();

        _inicializado = true;
    }
}
