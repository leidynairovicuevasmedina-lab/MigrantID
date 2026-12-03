
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MigrantID.Models;

namespace MigrantID.Services;

public class MigrantIDService
{
    public static MigrantIDService Instancia { get; } = new();

    public Documento? DocumentoEnEdicion { get; set; }

    private bool _inicializado;

    private int _siguienteIdDocumento = 1;
    private int _siguienteIdUsuario = 1;
    private int _siguienteIdVerificacion = 1;
    private int _siguienteIdSolicitud = 1;

    public List<Documento> Documentos { get; } = new();

    public ObservableCollection<Usuario> Usuarios
    { get; } = new();

    public ObservableCollection<Verificacion> Verificaciones
    { get; } = new();

    public ObservableCollection<SolicitudOrientacion> Solicitudes
    { get; } = new();


    public async Task InicializarAsync()
    {
        if (_inicializado)
        {
            return;
        }

        await DatabaseService.InicializarAsync();

        await CargarAsync();

        _inicializado = true;
    }


    public async Task CargarAsync()
    {
        await DatabaseService.InicializarAsync();

        var documentos = await DatabaseService.Connection
            .Table<Documento>()
            .ToListAsync();

        var usuarios = await DatabaseService.Connection
            .Table<Usuario>()
            .ToListAsync();

        var verificaciones = await DatabaseService.Connection
            .Table<Verificacion>()
            .ToListAsync();

        var solicitudes = await DatabaseService.Connection
            .Table<SolicitudOrientacion>()
            .ToListAsync();

        Documentos.Clear();
        Documentos.AddRange(documentos);

        Usuarios.Clear();

        foreach (var usuario in usuarios)
        {
            Usuarios.Add(usuario);
        }

        Verificaciones.Clear();

        foreach (var verificacion in verificaciones)
        {
            Verificaciones.Add(verificacion);
        }

        Solicitudes.Clear();

        foreach (var solicitud in solicitudes)
        {
            Solicitudes.Add(solicitud);
        }

        _siguienteIdDocumento = Documentos.Count == 0
            ? 1
            : Documentos.Max(x => x.IdDocumento) + 1;

        _siguienteIdUsuario = Usuarios.Count == 0
            ? 1
            : Usuarios.Max(x => x.IdUsuario) + 1;

        _siguienteIdVerificacion = Verificaciones.Count == 0
            ? 1
            : Verificaciones.Max(x => x.IdVerificacion) + 1;

        _siguienteIdSolicitud = Solicitudes.Count == 0
            ? 1
            : Solicitudes.Max(x => x.IdSolicitud) + 1;
    }


    public async Task<Documento> AgregarDocumentoAsync(
        Documento documento)
    {
        await InicializarAsync();

        await DatabaseService.Connection.InsertAsync(documento);

        Documentos.Add(documento);

        _siguienteIdDocumento = Math.Max(
            _siguienteIdDocumento,
            documento.IdDocumento + 1);

        return documento;
    }


    public async Task<bool> ActualizarDocumentoAsync(
        Documento actualizado)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .UpdateAsync(actualizado);

        if (resultado == 0)
        {
            return false;
        }

        int indice = Documentos.FindIndex(
            x => x.IdDocumento == actualizado.IdDocumento);

        if (indice >= 0)
        {
            Documentos[indice] = actualizado;
        }

        return true;
    }


    public async Task<bool> EliminarDocumentoAsync(int id)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .DeleteAsync<Documento>(id);

        if (resultado == 0)
        {
            return false;
        }

        var documento = ObtenerDocumentoPorId(id);

        if (documento != null)
        {
            Documentos.Remove(documento);
        }

        return true;
    }


    public async Task<Usuario> AgregarUsuarioAsync(
        Usuario usuario)
    {
        await InicializarAsync();

        await DatabaseService.Connection.InsertAsync(usuario);

        Usuarios.Add(usuario);

        _siguienteIdUsuario = Math.Max(
            _siguienteIdUsuario,
            usuario.IdUsuario + 1);

        return usuario;
    }


    public async Task<bool> ActualizarUsuarioAsync(
        Usuario actualizado)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .UpdateAsync(actualizado);

        if (resultado == 0)
        {
            return false;
        }

        for (int i = 0; i < Usuarios.Count; i++)
        {
            if (Usuarios[i].IdUsuario == actualizado.IdUsuario)
            {
                Usuarios[i] = actualizado;
                break;
            }
        }

        return true;
    }


    public async Task<bool> EliminarUsuarioAsync(int id)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .DeleteAsync<Usuario>(id);

        if (resultado == 0)
        {
            return false;
        }

        var usuario = ObtenerUsuarioPorId(id);

        if (usuario != null)
        {
            Usuarios.Remove(usuario);
        }

        return true;
    }


    public async Task<Verificacion> AgregarVerificacionAsync(
        Verificacion verificacion)
    {
        await InicializarAsync();

        await DatabaseService.Connection.InsertAsync(verificacion);

        Verificaciones.Add(verificacion);

        _siguienteIdVerificacion = Math.Max(
            _siguienteIdVerificacion,
            verificacion.IdVerificacion + 1);

        return verificacion;
    }


    public async Task<bool> ActualizarVerificacionAsync(
        Verificacion actualizada)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .UpdateAsync(actualizada);

        if (resultado == 0)
        {
            return false;
        }

        for (int i = 0; i < Verificaciones.Count; i++)
        {
            if (Verificaciones[i].IdVerificacion ==
                actualizada.IdVerificacion)
            {
                Verificaciones[i] = actualizada;
                break;
            }
        }

        return true;
    }


    public async Task<bool> EliminarVerificacionAsync(int id)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .DeleteAsync<Verificacion>(id);

        if (resultado == 0)
        {
            return false;
        }

        var verificacion = ObtenerVerificacionPorId(id);

        if (verificacion != null)
        {
            Verificaciones.Remove(verificacion);
        }

        return true;
    }


    public async Task<SolicitudOrientacion> AgregarSolicitudAsync(
        SolicitudOrientacion solicitud)
    {
        await InicializarAsync();

        await DatabaseService.Connection.InsertAsync(solicitud);

        Solicitudes.Add(solicitud);

        _siguienteIdSolicitud = Math.Max(
            _siguienteIdSolicitud,
            solicitud.IdSolicitud + 1);

        return solicitud;
    }


    public async Task<bool> ActualizarSolicitudAsync(
        SolicitudOrientacion actualizada)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .UpdateAsync(actualizada);

        if (resultado == 0)
        {
            return false;
        }

        for (int i = 0; i < Solicitudes.Count; i++)
        {
            if (Solicitudes[i].IdSolicitud ==
                actualizada.IdSolicitud)
            {
                Solicitudes[i] = actualizada;
                break;
            }
        }

        return true;
    }


    public async Task<bool> EliminarSolicitudAsync(int id)
    {
        await InicializarAsync();

        int resultado = await DatabaseService.Connection
            .DeleteAsync<SolicitudOrientacion>(id);

        if (resultado == 0)
        {
            return false;
        }

        var solicitud = ObtenerSolicitudPorId(id);

        if (solicitud != null)
        {
            Solicitudes.Remove(solicitud);
        }

        return true;
    }


    public List<Documento> ObtenerDocumentos()
    {
        return Documentos.ToList();
    }


    public Documento? ObtenerDocumentoPorId(int id)
    {
        return Documentos.FirstOrDefault(
            x => x.IdDocumento == id);
    }


    public Usuario? ObtenerUsuarioPorId(int id)
    {
        return Usuarios.FirstOrDefault(
            x => x.IdUsuario == id);
    }


    public Verificacion? ObtenerVerificacionPorId(int id)
    {
        return Verificaciones.FirstOrDefault(
            x => x.IdVerificacion == id);
    }


    public SolicitudOrientacion? ObtenerSolicitudPorId(int id)
    {
        return Solicitudes.FirstOrDefault(
            x => x.IdSolicitud == id);
    }


    public Documento AgregarDocumento(Documento documento)
    {
        documento.IdDocumento = _siguienteIdDocumento++;
        Documentos.Add(documento);
        return documento;
    }


    public bool ActualizarDocumento(Documento actualizado)
    {
        var existente =
            ObtenerDocumentoPorId(actualizado.IdDocumento);

        if (existente == null)
        {
            return false;
        }

        existente.TipoDocumento = actualizado.TipoDocumento;
        existente.NumeroDocumento = actualizado.NumeroDocumento;
        existente.PaisEmision = actualizado.PaisEmision;
        existente.FechaEmision = actualizado.FechaEmision;
        existente.FechaVencimiento = actualizado.FechaVencimiento;
        existente.Estado = actualizado.Estado;

        return true;
    }


    public bool EliminarDocumento(int id)
    {
        var documento = ObtenerDocumentoPorId(id);

        return documento != null &&
            Documentos.Remove(documento);
    }


    public Usuario AgregarUsuario(Usuario usuario)
    {
        usuario.IdUsuario = _siguienteIdUsuario++;
        Usuarios.Add(usuario);
        return usuario;
    }


    public bool ActualizarUsuario(Usuario actualizado)
    {
        for (int i = 0; i < Usuarios.Count; i++)
        {
            if (Usuarios[i].IdUsuario == actualizado.IdUsuario)
            {
                Usuarios[i] = actualizado;
                return true;
            }
        }

        return false;
    }


    public bool EliminarUsuario(int id)
    {
        var usuario = ObtenerUsuarioPorId(id);

        return usuario != null &&
            Usuarios.Remove(usuario);
    }


    public Verificacion AgregarVerificacion(
        Verificacion verificacion)
    {
        verificacion.IdVerificacion = _siguienteIdVerificacion++;

        Verificaciones.Add(verificacion);

        return verificacion;
    }


    public bool ActualizarVerificacion(
        Verificacion actualizada)
    {
        for (int i = 0; i < Verificaciones.Count; i++)
        {
            if (Verificaciones[i].IdVerificacion ==
                actualizada.IdVerificacion)
            {
                Verificaciones[i] = actualizada;
                return true;
            }
        }

        return false;
    }


    public bool EliminarVerificacion(int id)
    {
        var verificacion = ObtenerVerificacionPorId(id);

        return verificacion != null &&
            Verificaciones.Remove(verificacion);
    }


    public SolicitudOrientacion AgregarSolicitud(
        SolicitudOrientacion solicitud)
    {
        solicitud.IdSolicitud = _siguienteIdSolicitud++;

        Solicitudes.Add(solicitud);

        return solicitud;
    }


    public bool ActualizarSolicitud(
        SolicitudOrientacion actualizada)
    {
        for (int i = 0; i < Solicitudes.Count; i++)
        {
            if (Solicitudes[i].IdSolicitud ==
                actualizada.IdSolicitud)
            {
                Solicitudes[i] = actualizada;
                return true;
            }
        }

        return false;
    }


    public bool EliminarSolicitud(int id)
    {
        var solicitud = ObtenerSolicitudPorId(id);

        return solicitud != null &&
            Solicitudes.Remove(solicitud);
    }
}
