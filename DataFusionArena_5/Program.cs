using DataFusionArena_5;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace DataFusionArena_5
{
	internal class Program
	{
		[STAThread]
		static void Main(string[] args)
		{
			InicializarBD();

			var data = new List<DataItem>();

			data.AddRange(LeerJson());
			data.AddRange(LeerCsv());
			data.AddRange(LeerBD());

			var filtrados = FiltrarPorCategoria(data, "Tecnologia");
			var ordenados = OrdenarPorNombre(data);
			var duplicados = DetectarDuplicados(data);

			Console.WriteLine($"Total: {data.Count}");
			Console.WriteLine($"Filtrados: {filtrados.Count}");
			Console.WriteLine($"Duplicados: {duplicados.Count}");

			VisualizarTabla(data);
			var agrupados = AgruparPorCategoria(data);
			VisualizarGrafica(agrupados);

			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1(data));
		}

		// -------- JSON --------
		static List<DataItem> LeerJson()
		{
			var lista = new List<DataItem>();

			if (!File.Exists("Data/users.json")) return lista;

			string json = File.ReadAllText("Data/users.json");
			var users = JsonSerializer.Deserialize<List<UserJson>>(json);

			if (users == null) return lista;

			foreach (var u in users)
			{
				lista.Add(new DataItem
				{
					Id = u.id.ToString(),
					Nombre = u.name,
					Categoria = u.company?.name ?? "Sin categoria"
				});
			}

			return lista;
		}

		// -------- CSV --------
		static List<DataItem> LeerCsv()
		{
			var lista = new List<DataItem>();

			if (!File.Exists("Data/iris.csv")) return lista;

			var lines = File.ReadAllLines("Data/iris.csv");

			for (int i = 1; i < lines.Length; i++)
			{
				var parts = lines[i].Split(',');

				if (parts.Length < 5) continue;

				lista.Add(new DataItem
				{
					Id = i.ToString(),
					Nombre = parts[0],
					Categoria = parts[4]
				});
			}

			return lista;
		}

		// -------- BD --------
		static void InicializarBD()
		{
			var connection = new SqliteConnection("Data Source=data.db");
			connection.Open();

			var command = connection.CreateCommand();

			command.CommandText = @"
            CREATE TABLE IF NOT EXISTS productos (
                producto_id INTEGER PRIMARY KEY,
                nombre TEXT,
                categoria TEXT
            );

            DELETE FROM productos;

            INSERT INTO productos (nombre, categoria) VALUES
            ('Laptop', 'Tecnologia'),
            ('Mouse', 'Tecnologia'),
            ('Silla', 'Muebles');
            ";

			command.ExecuteNonQuery();
		}

		static List<DataItem> LeerBD()
		{
			var lista = new List<DataItem>();

			var connection = new SqliteConnection("Data Source=data.db");
			connection.Open();

			var command = connection.CreateCommand();
			command.CommandText = "SELECT * FROM productos";

			var reader = command.ExecuteReader();

			while (reader.Read())
			{
				lista.Add(new DataItem
				{
					Id = reader["producto_id"].ToString(),
					Nombre = reader["nombre"].ToString(),
					Categoria = reader["categoria"].ToString()
				});
			}

			return lista;
		}

		static Dictionary<string, List<DataItem>> AgruparPorCategoria(List<DataItem> data)
		{
			var diccionario = new Dictionary<string, List<DataItem>>();

			foreach (var item in data)
			{
				if (!diccionario.ContainsKey(item.Categoria))
					diccionario[item.Categoria] = new List<DataItem>();

				diccionario[item.Categoria].Add(item);
			}

			return diccionario;
		}

		static List<DataItem> FiltrarPorCategoria(List<DataItem> data, string categoria)
		{
			var resultado = new List<DataItem>();

			foreach (var item in data)
			{
				if (item.Categoria == categoria)
					resultado.Add(item);
			}

			return resultado;
		}

		static List<DataItem> OrdenarPorNombre(List<DataItem> data)
		{
			var lista = new List<DataItem>(data);

			for (int i = 0; i < lista.Count - 1; i++)
			{
				for (int j = 0; j < lista.Count - i - 1; j++)
				{
					if (string.Compare(lista[j].Nombre, lista[j + 1].Nombre) > 0)
					{
						var temp = lista[j];
						lista[j] = lista[j + 1];
						lista[j + 1] = temp;
					}
				}
			}

			return lista;
		}

		static List<DataItem> DetectarDuplicados(List<DataItem> data)
		{
			var duplicados = new List<DataItem>();
			var vistos = new Dictionary<string, bool>();

			foreach (var item in data)
			{
				if (vistos.ContainsKey(item.Id))
					duplicados.Add(item);
				else
					vistos[item.Id] = true;
			}

			return duplicados;
		}

		static void VisualizarTabla(List<DataItem> data)
		{
			Console.WriteLine("\n--- TABLA ---");
			Console.WriteLine("{0,-5} {1,-25} {2,-20}", "ID", "Nombre", "Categoria");

			foreach (var item in data)
			{
				Console.WriteLine("{0,-5} {1,-25} {2,-20}",
					item.Id, item.Nombre, item.Categoria);
			}
		}

		static void VisualizarGrafica(Dictionary<string, List<DataItem>> agrupados)
		{
			Console.WriteLine("\n--- GRAFICA ---");

			foreach (var categoria in agrupados)
			{
				int cantidad = categoria.Value.Count;
				int limite = cantidad > 20 ? 20 : cantidad;

				string barra = new string('█', limite);

				Console.WriteLine($"{categoria.Key,-15} {barra} ({cantidad})");
			}
		}
	}

	public class UserJson
	{
		public int id { get; set; }
		public string name { get; set; }
		public Company company { get; set; }
	}

	public class Company
	{
		public string name { get; set; }
	}
}