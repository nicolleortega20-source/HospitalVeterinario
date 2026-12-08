using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Modelos;
namespace HospitalVeterinario.Repositorios
{
    /// <summary>Guarda y consulta el historial en SQL Server.</summary>
    public static class AuditoriaRepositorio
    {
        /// <summary>Inserta una operación en la tabla AUDITORIA.</summary>
        public static void Agregar(Auditoria dato)
        {
            using var conexion = new Conexion().ObtenerConexion();
            using var comando = new SqlCommand("INSERT INTO AUDITORIA (Modulo, Accion, Descripcion, Resultado) VALUES (@modulo,@accion,@descripcion,@resultado)", conexion);
            comando.Parameters.Add("@modulo", SqlDbType.VarChar, 50).Value = dato.Modulo;
            comando.Parameters.Add("@accion", SqlDbType.VarChar, 50).Value = dato.Accion;
            comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 500).Value = dato.Descripcion;
            comando.Parameters.Add("@resultado", SqlDbType.VarChar, 20).Value = dato.Resultado;
            conexion.Open();
            comando.ExecuteNonQuery();
        }
        /// <summary>Obtiene el historial del más reciente al más antiguo.</summary>
        public static List<Auditoria> ObtenerAuditorias()
        {
            var lista = new List<Auditoria>();
            using var conexion = new Conexion().ObtenerConexion();
            using var comando = new SqlCommand("SELECT Id_Auditoria, Fecha, Modulo, Accion, Descripcion, Resultado FROM AUDITORIA ORDER BY Fecha DESC, Id_Auditoria DESC", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                lista.Add(new Auditoria { IdAuditoria = lector.GetInt32(0), Fecha = lector.GetDateTime(1), Modulo = lector.GetString(2), Accion = lector.GetString(3), Descripcion = lector.GetString(4), Resultado = lector.GetString(5) });
            return lista;
        }
    }
}
