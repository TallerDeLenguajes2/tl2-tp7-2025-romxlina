using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TP07.Models;

namespace TP07.Repositorios
{
    public class ProductoRepository
    {
        private string cadenaConexion = "Data Source=tienda.db;";

        // Crear un nuevo Presupuesto (cabecera + detalle)
        public void Crear(Presupuestos presupuesto)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sqlPresupuesto = "INSERT INTO Presupuesto (IdPresupuesto, nombreDestinatario, FechaCreacion) VALUES (@IdPresupuesto, @nombreDestinatario, @FechaCreacion)";

                using (var comando = new SqliteCommand(sqlPresupuesto, conexion))
                {
                    comando.Parameters.AddWithValue("@IdPresupuesto", presupuesto.IdPresupuesto);
                    comando.Parameters.AddWithValue("@nombreDestinatario", presupuesto.nombreDestinatario);
                    comando.Parameters.AddWithValue("@FechaCreacion", presupuesto.FechaCreacion);

                    comando.ExecuteNonQuery();
                }

                foreach (var item in presupuesto.detalle)
                {
                    string sqlDetalle = "INSERT INTO PresupuestosDetalle (IdPresupuesto, IdProducto, cantidad) VALUES (@IdPresupuesto, @IdProducto, @cantidad)";

                    using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
                    {
                        comandoDetalle.Parameters.AddWithValue("@IdPresupuesto", presupuesto.IdPresupuesto);
                        comandoDetalle.Parameters.AddWithValue("@IdProducto", item.producto.idProducto);
                        comandoDetalle.Parameters.AddWithValue("@cantidad", item.cantidad);

                        comandoDetalle.ExecuteNonQuery();
                    }
                }
            }
        }

        // Listar todos los Presupuestos (solo cabecera)
        public List<Presupuestos> GetAll()
        {
            var lista = new List<Presupuestos>();

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sql = "SELECT IdPresupuesto, nombreDestinatario, FechaCreacion FROM Presupuesto";

                using (var comando = new SqliteCommand(sql, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        var p = new Presupuestos
                        {
                            IdPresupuesto = lector.GetInt32(0),
                            nombreDestinatario = lector.GetString(1),
                            FechaCreacion = lector.GetDateTime(2),
                            detalle = new List<PresupuestosDetalle>()
                        };

                        lista.Add(p);
                    }
                }
            }

            return lista;
        }

        // Obtener Presupuesto por ID (cabecera + detalle)
        public Presupuestos GetById(int id)
        {
            Presupuestos presupuesto = null;

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sqlPresupuesto = "SELECT IdPresupuesto, nombreDestinatario, FechaCreacion FROM Presupuesto WHERE IdPresupuesto = @IdPresupuesto";

                using (var comando = new SqliteCommand(sqlPresupuesto, conexion))
                {
                    comando.Parameters.AddWithValue("@IdPresupuesto", id);

                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            presupuesto = new Presupuestos
                            {
                                IdPresupuesto = lector.GetInt32(0),
                                nombreDestinatario = lector.GetString(1),
                                FechaCreacion = lector.GetDateTime(2),
                                detalle = new List<PresupuestosDetalle>()
                            };
                        }
                        else
                        {
                            return null;
                        }
                    }
                }

                string sqlDetalle = "SELECT d.IdProducto, d.cantidad, p.descripcion, p.precio FROM PresupuestosDetalle d INNER JOIN Productos p ON p.idProducto = d.IdProducto WHERE d.IdPresupuesto = @IdPresupuesto";

                using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
                {
                    comandoDetalle.Parameters.AddWithValue("@IdPresupuesto", id);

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

        // Agregar un producto y cantidad a un presupuesto
        public void AgregarProductoAPresupuesto(int idPresupuesto, int idProducto, int cantidad)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sql = "INSERT INTO PresupuestosDetalle (IdPresupuesto, IdProducto, cantidad) VALUES (@IdPresupuesto, @IdProducto, @cantidad)";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@IdPresupuesto", idPresupuesto);
                    comando.Parameters.AddWithValue("@IdProducto", idProducto);
                    comando.Parameters.AddWithValue("@cantidad", cantidad);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // Eliminar un Presupuesto (detalle + cabecera)
        public bool Eliminar(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string sqlDetalle = "DELETE FROM PresupuestosDetalle WHERE IdPresupuesto = @IdPresupuesto";

                using (var comandoDetalle = new SqliteCommand(sqlDetalle, conexion))
                {
                    comandoDetalle.Parameters.AddWithValue("@IdPresupuesto", id);
                    comandoDetalle.ExecuteNonQuery();
                }

                string sqlPresupuesto = "DELETE FROM Presupuesto WHERE IdPresupuesto = @IdPresupuesto";

                using (var comandoPresupuesto = new SqliteCommand(sqlPresupuesto, conexion))
                {
                    comandoPresupuesto.Parameters.AddWithValue("@IdPresupuesto", id);

                    int filasAfectadas = comandoPresupuesto.ExecuteNonQuery();

                    return filasAfectadas > 0;
                }
            }
        }
    }
}
