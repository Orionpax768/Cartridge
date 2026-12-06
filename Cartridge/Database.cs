using System;
using System.Collections.Generic;
using Npgsql;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cartridge
{
    public class Repository<T> where T : BaseEntity, new()
    {
        public List<T> ExecuteQuery(string sql, Func<NpgsqlDataReader, T> mapper, params NpgsqlParameter[] parameters)
        {
            var result = new List<T>();
            using (var conn = DbManager.Instance.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(mapper(reader));
                        }
                    }
                }
            }
            return result;
        }
    }
}
