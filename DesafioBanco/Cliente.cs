using System;

namespace DesafioBanco
{
    /// <summary>
    /// Representa a un cliente del banco y su cuenta asociada.
    /// </summary>
    public class Cliente
    {
        // ---------- Atributos / Propiedades ----------
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public string NumeroCuenta { get; set; }

        // El saldo solo puede modificarse desde dentro de la clase (encapsulamiento),
        // así garantizamos que siempre cambie a través del método Depositar().
        public decimal Saldo { get; private set; }

        // ---------- Constructor ----------
        public Cliente(string nombre, string direccion, string telefono,
                        string correoElectronico, decimal saldoInicial, string numeroCuenta)
        {
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            CorreoElectronico = correoElectronico;
            Saldo = saldoInicial;
            NumeroCuenta = numeroCuenta;
        }

        // ---------- Métodos ----------

        /// <summary>
        /// Realiza un depósito a la cuenta del cliente.
        /// Si el monto depositado es mayor a $500.00, se otorga un bono
        /// de $0.10 por cada $10.00 depositados, el cual también se abona al saldo.
        /// </summary>
        /// <param name="monto">Monto a depositar (debe ser mayor a cero).</param>
        /// <returns>El bono otorgado (0 si no aplica).</returns>
        public decimal Depositar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto a depositar debe ser mayor a cero.");

            decimal bono = 0;

            if (monto > 500.00m)
            {
                // Cantidad de "bloques" de $10 completos dentro del monto depositado
                decimal vecesDeDiez = Math.Floor(monto / 10);
                bono = vecesDeDiez * 0.10m;
            }

            Saldo += monto + bono;

            return bono;
        }

        /// <summary>
        /// Devuelve toda la información asociada al cliente, formateada
        /// como un estado de cuenta.
        /// </summary>
        public string MostrarEstadoCuenta()
        {
            return
                "===== ESTADO DE CUENTA =====" + Environment.NewLine +
                $"Nombre:       {Nombre}" + Environment.NewLine +
                $"Dirección:    {Direccion}" + Environment.NewLine +
                $"Teléfono:     {Telefono}" + Environment.NewLine +
                $"Correo:       {CorreoElectronico}" + Environment.NewLine +
                $"N° de Cuenta: {NumeroCuenta}" + Environment.NewLine +
                $"Saldo actual: ${Saldo:N2}" + Environment.NewLine +
                "=============================";
        }

        public override string ToString()
        {
            return $"{NumeroCuenta} - {Nombre}";
        }
    }
}
