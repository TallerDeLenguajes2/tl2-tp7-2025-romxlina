using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TP07.Models;

namespace TP07.Repositorios
{
    public class PresupuestosRepository
    {
        private string cadenaConexion = "Data Source=tienda.db;";

        // 1) Crear un nuevo Presupuesto (cabecera + detalle)
        public void Crear(Presupuestos presupuesto)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sqlPresupuesto = "INSERT INTO Presupuestos (idPresupuesto, NombreDestinatario, FechaCreacion) VALUES (@idPresupuesto, @NombreDestinatario, @FechaCreacion)";

                using (var comando = new SqliteCommand(sqlPresupuesto, conexion))
                {
                    comando.Parameters.AddWithValue("@idPresupuesto", presupuesto.IdPresupuesto);
                    comando.Parameters.AddWithValue("@NombreDestinatario", presupuesto.nombreDestinatario);
                    comando.Parameters.AddWithValue("@FechaCreacion", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));

                    comando.ExecuteNonQuery();
                }

                foreach (var item in presupuesto.detalle)
                {
                    string sqlDetalle = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPresupuesto, @idProducto, @Cantidad)";

                    using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
                    {
                        comandoDetalle.Parameters.AddWithValue("@idPresupuesto", presupuesto.IdPresupuesto);
                        comandoDetalle.Parameters.AddWithValue("@idProducto", item.producto.idProducto);
                        comandoDetalle.Parameters.AddWithValue("@Cantidad", item.cantidad);

                        comandoDetalle.ExecuteNonQuery();
                    }
                }
            }
        }

        // 2) Listar todos los Presupuestos (solo cabecera)
        public List<Presupuestos> GetAll()
        {
            var lista = new List<Presupuestos>();

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sql = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos";

                using (var comando = new SqliteCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        var p = new Presupuestos
                        {
                            IdPresupuesto = lector.GetInt32(0),
                            nombreDestinatario = lector.GetString(1),
                            FechaCreacion = DateTime.Parse(lector.GetString(2)),
                            detalle = new List<PresupuestosDetalle>()
                        };

                        lista.Add(p);
                    }
                }
            }

            return lista;
        }

        // 3) Obtener un Presupuesto por ID (cabecera + detalle)
        public Presupuestos GetById(int id)
        {
            Presupuestos presupuesto = null;

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sqlPresupuesto = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos WHERE idPresupuesto = @idPresupuesto";

                using (var comando = new SqliteCommand(sqlPresupuesto, conexion))
                {
                    comando.Parameters.AddWithValue("@idPresupuesto", id);

                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            presupuesto = new Presupuestos
                            {
                                IdPresupuesto = lector.GetInt32(0),
                                nombreDestinatario = lector.GetString(1),
                                FechaCreacion = DateTime.Parse(lector.GetString(2)),
                                detalle = new List<PresupuestosDetalle>()
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }

                string sqlDetalle = "SELECT d.idProducto, d.Cantidad, p.Descripcion, p.Precio FROM PresupuestosDetalle d INNER JOIN Productos p ON p.idProducto = d.idProducto WHERE d.idPresupuesto = @idPresupuesto";

                using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
                {
                    comandoDetalle.Parameters.AddWithValue("@idPresupuesto", id);

                    using (var lectorDetalle = comandoDetalle.ExecuteReader())
                    {
                        while (lectorDetalle.Read())
                        {
                            var prod = new Producto
                            {
                                idProducto = lectorDetalle.GetInt32(0),
                                descripcion = lectorDetalle.GetString(2),
                                precio = lectorDetalle.GetInt32(3)
                            };

                            var det = new PresupuestosDetalle
                            {
                                producto = prod,
                                cantidad = lectorDetalle.GetInt32(1)
                            };

                            presupuesto.detalle.Add(det);
                        }
                    }
                }
            }

            return presupuesto;
        }

        // 4) Agregar un producto y cantidad a un presupuesto
        public void AgregarProductoAPresupuesto(int idPresupuesto, int idProducto, int cantidad)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sql = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPresupuesto, @idProducto, @Cantidad)";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@idPresupuesto", idPresupuesto);
                    comando.Parameters.AddWithValue("@idProducto", idProducto);
                    comando.Parameters.AddWithValue("@Cantidad", cantidad);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 5) Eliminar un Presupuesto (detalle + cabecera)
        public bool Eliminar(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sqlDetalle = "DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @idPresupuesto";

                using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
                {
                    comandoDetalle.Parameters.AddWithValue("@idPresupuesto", id);
                    comandoDetalle.ExecuteNonQuery();
                }

                string sqlPresupuesto = "DELETE FROM Presupuestos WHERE idPresupuesto = @idPresupuesto";

                using (var comandoPresupuesto = new SqliteCommand(sqlPresupuesto, conexion))
                {
                    comandoPresupuesto.Parameters.AddWithValue("@idPresupuesto", id);

                    int filasAfectadas = comandoPresupuesto.ExecuteNonQuery();

                    return filasAfectadas > 0;
                }
            }
        }
    }
}
