using System;
using System.Collections.Generic;
using Npgsql;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cartridge
{
    public sealed class DbManager
    {
        private static DbManager _instance;
        private readonly string _connStr = "Host=localhost;Port=5432;Database=Cartridges;Username=postgres;Password=5432;";

        private DbManager() { }
        public static DbManager Instance => _instance ?? (_instance = new DbManager());

        public NpgsqlConnection GetConnection() => new NpgsqlConnection(_connStr);

        // Обобщенный метод (Generics) для любого SELECT-запроса
        public List<T> GetList<T>(string sql, Func<NpgsqlDataReader, T> map, NpgsqlParameter param = null) where T : BaseEntity
        {
            var list = new List<T>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (param != null) cmd.Parameters.Add(param);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(map(r));
                }
            }
            return list;
        }
    }
}