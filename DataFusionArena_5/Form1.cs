using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DataFusionArena_5
{
	public partial class Form1 : Form
	{
		List<DataItem> data;

		public Form1(List<DataItem> datos)
		{
			InitializeComponent();
			data = datos;
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			dataGridView.DataSource = data;
		}

		private Dictionary<string, List<DataItem>> AgruparPorCategoria(List<DataItem> data)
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
	}
}