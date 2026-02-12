using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Web.Script.Serialization;

/// <summary>
/// Descripción breve de BitacoraService
/// </summary>
public class BitacoraService
{
    private readonly string _rutaBitacora;
    private readonly JavaScriptSerializer _serializer;
    private readonly string _claveEncriptacion;

    public BitacoraService()
    {
        _rutaBitacora = HostingEnvironment.MapPath("~/App_Data/bitacora_autenticador.json");
        _serializer = new JavaScriptSerializer();
        _claveEncriptacion = "ClaveBitacoraSecreta1234567890"; // 32 caracteres para AES
    }

    public void Registrar(object solicitud, object respuesta, Exception excepcion = null)
    {
        try
        {
            var registro = new
            {
                FechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Solicitud = EncriptarCamposSensibles(solicitud),
                Respuesta = EncriptarCamposSensibles(respuesta),
                Excepcion = excepcion != null ? excepcion.Message: null
            };

            GuardarEnArchivo(registro);
        }
        catch (Exception ex)
        {
            // Fallback: guardar error en archivo separado
            GuardarError("Error en bitácora: " + ex.Message);
        }
    }

    private object EncriptarCamposSensibles(object obj)
    {
        if (obj == null) return null;

        var dict = _serializer.Serialize(obj);
        var dictDeserialized = _serializer.Deserialize<Dictionary<string, object>>(dict);

        // Campos sensibles a encriptar
        var camposSensibles = new[] { "contrasena", "clave", "password", "usuario" };

        foreach (var campo in camposSensibles)
        {
            if (dictDeserialized.ContainsKey(campo) && dictDeserialized[campo] != null)
            {
                string valorOriginal = dictDeserialized[campo].ToString();
                if (!string.IsNullOrWhiteSpace(valorOriginal))
                {
                    dictDeserialized[campo + "_encriptado"] = EncriptarAES(valorOriginal);
                    dictDeserialized[campo] = "***ENCRIPTADO***";
                }
            }
        }

        return dictDeserialized;
    }

    private string EncriptarAES(string texto)
    {
        try
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(_claveEncriptacion);
                aes.IV = new byte[16]; // IV fijo para consistencia

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] buffer = Encoding.UTF8.GetBytes(texto);
                byte[] encrypted = encryptor.TransformFinalBlock(buffer, 0, buffer.Length);

                return Convert.ToBase64String(encrypted);
            }
        }
        catch
        {
            return "ERROR_ENCRIPTACION";
        }
    }

    private void GuardarEnArchivo(object registro)
    {
        try
        {
            List<object> registrosExistentes = new List<object>();

            // Leer registros existentes
            if (File.Exists(_rutaBitacora))
            {
                string contenido = File.ReadAllText(_rutaBitacora);
                if (!string.IsNullOrWhiteSpace(contenido))
                {
                    registrosExistentes = _serializer.Deserialize<List<object>>(contenido);
                }
            }

            // Agregar nuevo registro
            registrosExistentes.Add(registro);

            // Escribir de vuelta al archivo
            string nuevoContenido = _serializer.Serialize(registrosExistentes);
            File.WriteAllText(_rutaBitacora, nuevoContenido);
        }
        catch (Exception ex)
        {
            GuardarError("Error guardando bitácora: " + ex.Message);
        }
    }

    private void GuardarError(string mensajeError)
    {
        try
        {
            string rutaError = HostingEnvironment.MapPath("~/App_Data/bitacora_errors.log");
            string directorioError = Path.GetDirectoryName(rutaError);

            if (!Directory.Exists(directorioError))
            {
                Directory.CreateDirectory(directorioError);
            }

            string lineaError = string.Format("{0} - {1}{2}",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                mensajeError,
                Environment.NewLine);

            File.AppendAllText(rutaError, lineaError, Encoding.UTF8);
        }
        catch
        {
            // Último recurso: no hacer nada si falla el log de errores
        }
    }

    // Método adicional para obtener estadísticas de la bitácora
    public Dictionary<string, object> ObtenerEstadisticas()
    {
        try
        {
            if (!File.Exists(_rutaBitacora))
            {
                return new Dictionary<string, object>
                {
                    { "Mensaje", "No existe archivo de bitácora" },
                    { "TotalRegistros", 0 }
                };
            }

            string contenido = File.ReadAllText(_rutaBitacora, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(contenido))
            {
                return new Dictionary<string, object>
                {
                    { "Mensaje", "Bitácora vacía" },
                    { "TotalRegistros", 0 }
                };
            }

            var registros = _serializer.Deserialize<List<object>>(contenido);

            string ultimoRegistro = "N/A";
            if (registros.Count > 0)
            {
                var ultimo = (Dictionary<string, object>)registros[registros.Count - 1];
                ultimoRegistro = ultimo["FechaHora"].ToString();
            }

            return new Dictionary<string, object>
            {
                { "TotalRegistros", registros.Count },
                { "UltimoRegistro", ultimoRegistro },
                { "Archivo", _rutaBitacora }
            };
        }
        catch (Exception ex)
        {
            return new Dictionary<string, object>
            {
                { "Error", ex.Message },
                { "Mensaje", "Error obteniendo estadísticas" }
            };
        }
    }
}