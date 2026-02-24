using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestiondesUtilisateur
{
	public static class Database
	{
		private static string connectionString = "Server=127.0.0.1;Database=suivi;Uid=root;Pwd=;";

		public static MySqlConnection GetConnection()
		{
			return new MySqlConnection(connectionString);
		}
	}
}
