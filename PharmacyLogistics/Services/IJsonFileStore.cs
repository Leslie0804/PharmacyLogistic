namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Lectura y escritura de cualquier tipo en archivos JSON. Los servicios dependen de esta interfaz y no de
    /// System.Text.Json directamente (DIP), así se pueden probar o cambiar de formato sin modificarlos.
    /// </summary>
    public interface IJsonFileStore
    {
        /// <summary>Lee un archivo JSON y lo convierte al tipo <typeparamref name="T"/>.</summary>
        /// <exception cref="JsonFileException">
        /// Si el archivo no existe, no se puede leer o el JSON es inválido.
        /// </exception>
        T Load<T>(string filePath);

        /// <summary>Escribe el contenido como JSON con sangría (reemplaza el archivo si ya existe).</summary>
        /// <exception cref="JsonFileException">Si el archivo no se puede escribir.</exception>
        void Save<T>(string filePath, T content);
    }
}
