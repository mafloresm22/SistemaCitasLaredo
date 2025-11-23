using System.Security.Cryptography;
using System.Text;

namespace Layer.Aplication.Security
{
    public static class SecurityHelper
    {
        // Se mantiene el tamaño de la clave para compatibilidad, aunque no se usa en HMAC.
        public const int KeySize = 32;

        /// <summary>
        /// Verifica una contraseña en texto plano contra el hash y salt almacenados,
        /// utilizando el algoritmo HMACSHA512 (para coincidir con el registro).
        /// </summary>
        /// <param name="password">Contraseña en texto plano ingresada por el usuario.</param>
        /// <param name="storedHash">El hash almacenado en la base de datos.</param>
        /// <param name="storedSalt">El salt almacenado en la base de datos (que es la clave HMAC).</param>
        /// <returns>True si la contraseña coincide.</returns>
        public static bool VerificarContrasena(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (storedHash == null || storedSalt == null)
            {
                return false;
            }

            // CLAVE: Usamos HMACSHA512 e inicializamos con el 'salt' almacenado (que es la clave HMAC).
            using var hmac = new HMACSHA512(storedSalt);

            // 1. Calcular el hash de la contraseña ingresada
            byte[] computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            // 2. Comparar el hash calculado con el hash almacenado
            // Se usa FixedTimeEquals para prevención de ataques de tiempo.
            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
        public static void CrearPasswordHash(string contrasena, out byte[] hash, out byte[] salt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512();
            salt = hmac.Key; // salt generado automáticamente
            hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(contrasena));
        }
    }
}
