namespace Layer.Aplication.Services
{
    public abstract class BaseService
    {
        /// <summary>
        /// Convierte una cadena a mayúsculas (culturalmente independiente) y elimina los espacios en blanco de inicio y fin.
        /// Utilizado para asegurar la unicidad y consistencia en la base de datos.
        /// </summary>
        /// <param name="input">La cadena a normalizar.</param>
        /// <returns>La cadena normalizada (Uppercase y Trim).</returns>
        protected string NormalizarCampo(string input)
        {
            if (input == null)
            {
                return string.Empty;
            }
            // Utiliza ToUpperInvariant() y Trim()
            return input.ToUpperInvariant().Trim();
        }
    }
}
