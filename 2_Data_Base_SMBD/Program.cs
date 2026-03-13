using System;
using MySql.Data.MySqlClient;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;

namespace DataBaseChoice
{
    class Program
    {
        // Imprime un lector (DbDataReader) con columnas alineadas
        // Opcionalmente recibe un orden preferido de columnas (case-insensitive)
        static void PrintReader(DbDataReader reader, string[] preferredOrder = null)
        {
            int fieldCount = reader.FieldCount;

            // Obtener nombres de columnas
            var colNames = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++) colNames[i] = reader.GetName(i);

            // Determinar orden de columnas: preferidas primero (si están presentes), luego las restantes
            var orderedIndices = new List<int>(fieldCount);
            var used = new bool[fieldCount];
            if (preferredOrder != null)
            {
                foreach (var pref in preferredOrder)
                {
                    for (int i = 0; i < fieldCount; i++)
                    {
                        if (!used[i] && string.Equals(colNames[i], pref, StringComparison.OrdinalIgnoreCase))
                        {
                            orderedIndices.Add(i);
                            used[i] = true;
                            break;
                        }
                    }
                }
            }
            for (int i = 0; i < fieldCount; i++) if (!used[i]) orderedIndices.Add(i);

            // Calcular anchos
            var widths = new int[orderedIndices.Count];
            for (int i = 0; i < orderedIndices.Count; i++) widths[i] = colNames[orderedIndices[i]].Length;

            // Leer todas las filas y guardar valores
            var rows = new List<object[]>();
            while (reader.Read())
            {
                var row = new object[fieldCount];
                for (int i = 0; i < fieldCount; i++)
                {
                    var val = reader.GetValue(i);
                    var s = val == DBNull.Value ? "NULL" : val.ToString();
                    row[i] = s;
                }
                // Actualizar anchos según orden para que la columna sea tan ancha como el dato más largo
                for (int j = 0; j < orderedIndices.Count; j++)
                {
                    var origIndex = orderedIndices[j];
                    var s = (string)row[origIndex];
                    if (s.Length > widths[j]) widths[j] = s.Length;
                }
                rows.Add(row);
            }

            // Imprimir cabeceras
            for (int j = 0; j < orderedIndices.Count; j++)
            {
                var name = colNames[orderedIndices[j]];
                Console.Write(name.PadRight(widths[j]));
                if (j < orderedIndices.Count - 1) Console.Write(" | ");
            }
            Console.WriteLine();

            // Línea separadora
            for (int j = 0; j < orderedIndices.Count; j++)
            {
                Console.Write(new string('-', widths[j]));
                if (j < orderedIndices.Count - 1) Console.Write("-+-");
            }
            Console.WriteLine();

            // Imprimir filas
            foreach (var row in rows)
            {
                for (int j = 0; j < orderedIndices.Count; j++)
                {
                    var origIndex = orderedIndices[j];
                    var s = (string)row[origIndex];
                    Console.Write(s.PadRight(widths[j]));
                    if (j < orderedIndices.Count - 1) Console.Write(" | ");
                }
                Console.WriteLine();
            }
        }

        static void Main()
        {
            // Cadenas de conexión
            string connStringMariaDB = "Server=localhost;Port=1436;Database=pubs;Uid=Alan_lim;Pwd=Nintendo64*;";
            string connStringSql = "Server=localhost,1435;Database=pubs;User Id=Alan_lim;Password=Nintendo64*; TrustServerCertificate=true;";

            // Orden preferido de columnas para authors
            string[] preferredAuthorsOrder = new[] { "au_id", "au_lname", "au_fname", "phone", "address", "city", "state", "zip", "contract" };

            Console.WriteLine("Elige una base de datos:");
            Console.WriteLine("1. Base de Datos A (MariaDB - Docker)");
            Console.WriteLine("2. Base de Datos B (SQL Server - Docker)");
            Console.Write("Ingresa el número de tu elección: ");
            string choice = Console.ReadLine();

            Console.WriteLine(); // Salto de línea por estética

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Has elegido la Base de Datos A (MariaDB). Intentando conectar...\n");
                    try
                    {
                        using (var connection = new MySqlConnection(connStringMariaDB))
                        {
                            connection.Open();
                            Console.WriteLine($"Conexión exitosa. Versión del servidor: {connection.ServerVersion}\n");

                            using (var cmd = connection.CreateCommand())
                            {
                                cmd.CommandText = "SELECT * FROM authors;";
                                using (var reader = cmd.ExecuteReader())
                                {
                                    PrintReader(reader, preferredAuthorsOrder);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al conectar o consultar: {ex.Message}");
                    }
                    break;

                case "2":
                    Console.WriteLine("Has elegido la Base de Datos B (SQL Server). Intentando conectar...\n");
                    try
                    {
                        using (var sqlConn = new Microsoft.Data.SqlClient.SqlConnection(connStringSql))
                        {
                            sqlConn.Open();
                            Console.WriteLine($"Conexión exitosa a SQL Server. Versión del servidor: {sqlConn.ServerVersion}\n");

                            using (var cmd = sqlConn.CreateCommand())
                            {
                                cmd.CommandText = "SELECT * FROM authors;";
                                using (var reader = cmd.ExecuteReader())
                                {
                                    // REUTILIZAMOS LA MISMA FUNCIÓN AQUÍ
                                    PrintReader(reader, preferredAuthorsOrder);
                                    
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al conectar o consultar en SQL Server: {ex.Message}");
                    }
                    break;

                default:
                    Console.WriteLine("Opción no válida. Por favor, elige 1 o 2.");
                    break;
            }
  

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

    }
}