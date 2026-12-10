using System.Text.Encodings.Web;
using System.Text.Json;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Lee y escribe cualquier tipo en JSON con System.Text.Json (incluido en .NET, sin paquetes externos). Es un
    /// solo par de métodos genéricos, <see cref="Load{T}"/> ("Cargar") y <see cref="Save{T}"/> ("Guardar"), que se
    /// reutilizan para cualquier tipo en lugar de un método distinto por cada tipo de archivo.
    /// </summary>
    /// <remarks>
    /// Los tipos que se leen y escriben usan arreglos <c>T[]</c>, no colecciones de .NET. Los nombres de las
    /// propiedades no distinguen mayúsculas, se permiten comentarios y comas finales, y los acentos se escriben tal
    /// cual para que el archivo sea legible.
    /// </remarks>
    public sealed class JsonFileStore : IJsonFileStore
    {
        private const string ReadOperation = "leer el archivo JSON";
        private const string WriteOperation = "guardar el archivo JSON";

        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// Lee el archivo y lo convierte al tipo <typeparamref name="T"/>. Tiempo O(n), espacio O(n), n = tamaño del
        /// archivo.
        /// </summary>
        /// <exception cref="JsonFileException">
        /// Si la ruta está vacía, el archivo no existe o no se puede leer, el JSON está mal formado o es "null".
        /// </exception>
        public T Load<T>(string filePath)
        {
            string path = RequirePath(filePath, ReadOperation);
            if (!File.Exists(path))
            {
                throw new JsonFileException(ReadOperation, $"no existe el archivo '{path}'");
            }

            return Deserialize<T>(ReadText(path), path);
        }

        /// <summary>
        /// Escribe el contenido como JSON con sangría. Tiempo O(n), espacio O(n), n = tamaño del contenido.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el contenido es nulo.</exception>
        /// <exception cref="JsonFileException">Si la ruta está vacía o el archivo no se puede escribir.</exception>
        public void Save<T>(string filePath, T content)
        {
            string path = RequirePath(filePath, WriteOperation);
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content), "No se puede guardar un contenido nulo en JSON.");
            }

            WriteText(path, JsonSerializer.Serialize(content, Options));
        }

        private static string RequirePath(string filePath, string operation)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new JsonFileException(operation, "no se indicó la ruta del archivo");
            }

            return filePath.Trim();
        }

        private static T Deserialize<T>(string json, string path)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(json, Options)
                    ?? throw new JsonFileException(ReadOperation, $"el archivo '{Path.GetFileName(path)}' está vacío");
            }
            catch (JsonException exception)
            {
                long line = (exception.LineNumber ?? 0) + 1;
                throw new JsonFileException(
                    ReadOperation,
                    $"el archivo '{Path.GetFileName(path)}' no tiene un formato JSON válido (revisa la línea {line})",
                    exception);
            }
        }

        private static string ReadText(string path)
        {
            try
            {
                return File.ReadAllText(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                throw new JsonFileException(ReadOperation, $"no se pudo abrir '{path}'", exception);
            }
        }

        private static void WriteText(string path, string json)
        {
            try
            {
                File.WriteAllText(path, json);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                throw new JsonFileException(WriteOperation, $"no se pudo escribir '{path}'", exception);
            }
        }
    }
}
