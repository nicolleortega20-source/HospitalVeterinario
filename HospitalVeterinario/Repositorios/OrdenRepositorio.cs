using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Repositorios
{
    /// <summary>Administra las órdenes y sus detalles en SQL Server.</summary>
    public static class OrdenRepositorio
    {
        private const string Campos = "Id_Orden, Id_Mascota, Id_Veterinario, Fecha, Hora_Inicio, Hora_Fin, Diagnostico, Tipo_Servicio, Estatus, Subtotal, Impuesto, Total";

        /// <summary>Consulta todas las órdenes.</summary>
        public static List<OrdenServicio> ObtenerOrdenes()
        {
            var ordenes = new List<OrdenServicio>();
            using var cn = new Conexion().ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand("SELECT " + Campos + " FROM ORDEN_SERVICIO ORDER BY Fecha, Hora_Inicio", cn);
            using (var dr = cmd.ExecuteReader())
                while (dr.Read()) ordenes.Add(LeerOrden(dr));
            foreach (var orden in ordenes)
                orden.Detalles = LeerDetalles(cn, orden.IdOrden);
            return ordenes;
        }

        /// <summary>Busca una orden por su identificador.</summary>
        public static OrdenServicio? ObtenerOrdenPorClave(int id)
        {
            using var cn = new Conexion().ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand("SELECT " + Campos + " FROM ORDEN_SERVICIO WHERE Id_Orden=@id", cn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            OrdenServicio? orden = null;
            using (var dr = cmd.ExecuteReader())
                if (dr.Read()) orden = LeerOrden(dr);
            if (orden != null) orden.Detalles = LeerDetalles(cn, id);
            return orden;
        }

        /// <summary>Comprueba si existe una orden.</summary>
        public static bool ExisteOrden(int id) => ObtenerOrdenPorClave(id) != null;

        /// <summary>Registra una orden con sus servicios.</summary>
        public static bool AgregarOrden(OrdenServicio orden)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Orden", "Agregar", $"ID: {orden.IdOrden}", () => AgregarOrdenInterno(orden));
        }

        private static bool AgregarOrdenInterno(OrdenServicio orden) => Guardar(orden, false);

        /// <summary>Actualiza una orden con sus servicios.</summary>
        public static bool ActualizarOrden(OrdenServicio orden)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Orden", "Actualizar", $"ID: {orden.IdOrden}", () => ActualizarOrdenInterno(orden));
        }

        private static bool ActualizarOrdenInterno(OrdenServicio orden) => Guardar(orden, true);

        /// <summary>Cancela una orden sin eliminar su historial.</summary>
        public static bool CancelarOrden(int id)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Orden", "Cancelar", $"ID: {id}", () => CancelarOrdenInterno(id));
        }

        private static bool CancelarOrdenInterno(int id)
        {
            using var cn = new Conexion().ObtenerConexion();
            cn.Open();
            using var cmd = new SqlCommand("UPDATE ORDEN_SERVICIO SET Estatus='Cancelada' WHERE Id_Orden=@id AND Estatus IN ('Pendiente','En Proceso')", cn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            return cmd.ExecuteNonQuery() > 0;
        }

        /// <summary>Comprueba si el veterinario tiene una cita que se cruza.</summary>
        public static bool ExisteCruceHorario(int idVeterinario, DateTime fecha, TimeSpan inicio, TimeSpan fin, int idExcluir = 0)
        {
            using var cn = new Conexion().ObtenerConexion();
            cn.Open();
            return ExisteCruce(cn, null, idVeterinario, fecha, inicio, fin, idExcluir);
        }

        private static bool ExisteCruce(SqlConnection cn, SqlTransaction? tx, int veterinario, DateTime fecha, TimeSpan inicio, TimeSpan fin, int excluir)
        {
            using var cmd = new SqlCommand(@"SELECT COUNT(*) FROM ORDEN_SERVICIO
                WHERE Id_Veterinario=@vet AND Fecha=@fecha AND Id_Orden<>@excluir
                AND Estatus<>'Cancelada' AND Hora_Inicio<@fin AND Hora_Fin>@inicio", cn, tx);
            cmd.Parameters.Add("@vet", SqlDbType.Int).Value = veterinario;
            cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = fecha.Date;
            cmd.Parameters.Add("@inicio", SqlDbType.Time).Value = inicio;
            cmd.Parameters.Add("@fin", SqlDbType.Time).Value = fin;
            cmd.Parameters.Add("@excluir", SqlDbType.Int).Value = excluir;
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // Guardamos la orden y los detalles en una sola transacción.
        private static bool Guardar(OrdenServicio orden, bool modificar)
        {
            if (!OrdenServicioServicio.ValidarOrden(orden))
                throw new ArgumentException("Los datos de la orden no son válidos.");
            OrdenServicioServicio.CalcularTotales(orden);
            using var cn = new Conexion().ObtenerConexion();
            cn.Open();
            using var tx = cn.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                if (orden.Estatus != "Cancelada" && ExisteCruce(cn, tx, orden.IdVeterinario, orden.Fecha, orden.HoraInicio, orden.HoraFin, modificar ? orden.IdOrden : 0))
                    throw new InvalidOperationException("El veterinario ya tiene una cita en ese horario.");
                string sql = modificar ? @"UPDATE ORDEN_SERVICIO SET Id_Mascota=@mascota, Id_Veterinario=@vet, Fecha=@fecha, Hora_Inicio=@inicio, Hora_Fin=@fin, Diagnostico=@diagnostico, Tipo_Servicio=@tipo, Estatus=@estatus, Subtotal=@subtotal, Impuesto=@impuesto, Total=@total WHERE Id_Orden=@id AND Estatus IN ('Pendiente','En Proceso')" :
                    "INSERT INTO ORDEN_SERVICIO (" + Campos + ") VALUES (@id,@mascota,@vet,@fecha,@inicio,@fin,@diagnostico,@tipo,@estatus,@subtotal,@impuesto,@total)";
                using (var cmd = new SqlCommand(sql, cn, tx))
                {
                    ParametrosOrden(cmd, orden);
                    if (cmd.ExecuteNonQuery() == 0) { tx.Rollback(); return false; }
                }
                if (modificar)
                {
                    using var borrar = new SqlCommand("DELETE FROM DETALLE_ORDEN WHERE Id_Orden=@id", cn, tx);
                    borrar.Parameters.Add("@id", SqlDbType.Int).Value = orden.IdOrden;
                    borrar.ExecuteNonQuery();
                }
                foreach (var detalle in orden.Detalles)
                {
                    using var cmd = new SqlCommand("INSERT INTO DETALLE_ORDEN (Id_Orden,Id_Servicio,Cantidad,Precio_Unitario) VALUES (@id,@servicio,@cantidad,@precio)", cn, tx);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = orden.IdOrden;
                    cmd.Parameters.Add("@servicio", SqlDbType.Int).Value = detalle.IdServicio;
                    cmd.Parameters.Add("@cantidad", SqlDbType.Int).Value = detalle.Cantidad;
                    DecimalParametro(cmd, "@precio", detalle.PrecioUnitario);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
                return true;
            }
            catch
            {
                if (tx.Connection != null) tx.Rollback();
                throw;
            }
        }

        private static void DecimalParametro(SqlCommand cmd, string nombre, decimal valor)
        {
            var p = cmd.Parameters.Add(nombre, SqlDbType.Decimal);
            p.Precision = 10;
            p.Scale = 2;
            p.Value = valor;
        }

        private static void ParametrosOrden(SqlCommand cmd, OrdenServicio o)
        {
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = o.IdOrden;
            cmd.Parameters.Add("@mascota", SqlDbType.Int).Value = o.IdMascota;
            cmd.Parameters.Add("@vet", SqlDbType.Int).Value = o.IdVeterinario;
            cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = o.Fecha.Date;
            cmd.Parameters.Add("@inicio", SqlDbType.Time).Value = o.HoraInicio;
            cmd.Parameters.Add("@fin", SqlDbType.Time).Value = o.HoraFin;
            cmd.Parameters.Add("@diagnostico", SqlDbType.VarChar, 250).Value = o.Diagnostico;
            cmd.Parameters.Add("@tipo", SqlDbType.VarChar, 20).Value = o.TipoServicio;
            cmd.Parameters.Add("@estatus", SqlDbType.VarChar, 20).Value = o.Estatus;
            DecimalParametro(cmd, "@subtotal", o.Subtotal);
            DecimalParametro(cmd, "@impuesto", o.Impuesto);
            DecimalParametro(cmd, "@total", o.Total);
        }

        private static OrdenServicio LeerOrden(SqlDataReader dr)
        {
            return new OrdenServicio
            {
                IdOrden = dr.GetInt32(0),
                IdMascota = dr.GetInt32(1),
                IdVeterinario = dr.GetInt32(2),
                Fecha = dr.GetDateTime(3),
                HoraInicio = dr.GetTimeSpan(4),
                HoraFin = dr.GetTimeSpan(5),
                Diagnostico = dr.IsDBNull(6) ? "" : dr.GetString(6),
                TipoServicio = dr.GetString(7),
                Estatus = dr.GetString(8),
                Subtotal = dr.GetDecimal(9),
                Impuesto = dr.GetDecimal(10),
                Total = dr.GetDecimal(11)
            };
        }

        private static List<DetalleOrden> LeerDetalles(SqlConnection cn, int id)
        {
            var detalles = new List<DetalleOrden>();
            using var cmd = new SqlCommand("SELECT Id_Orden, Id_Servicio, Cantidad, Precio_Unitario FROM DETALLE_ORDEN WHERE Id_Orden=@id", cn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) detalles.Add(new DetalleOrden { IdOrden = dr.GetInt32(0), IdServicio = dr.GetInt32(1), Cantidad = dr.GetInt32(2), PrecioUnitario = dr.GetDecimal(3) });
            return detalles;
        }
    }
}