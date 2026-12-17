using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Responsi
{
    public static class Db
    {
        public static string ConnString =
            "Host=localhost;Port=5433;Username=postgres;Password=Stecko123;Database=responsi";

        public static DataTable Query(string sql, params (string, object)[] args)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            foreach (var (nama, nilai) in args) cmd.Parameters.AddWithValue(nama, nilai);
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        public static int Exec(string sql, params (string, object)[] args)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            foreach (var (nama, nilai) in args) cmd.Parameters.AddWithValue(nama, nilai);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}

