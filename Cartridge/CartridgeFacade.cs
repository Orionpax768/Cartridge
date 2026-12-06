using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Cartridge
{
    public class CartridgeFacade
    {
        private readonly DbManager _db = DbManager.Instance;

        public List<LookupItem> GetPrinters() =>
            _db.GetList("SELECT id, title FROM printers ORDER BY title",
                r => new LookupItem { Id = r.GetInt32(0), Title = r.GetString(1) });

        public List<LookupItem> GetStatuses() =>
            _db.GetList("SELECT id, title FROM statuses ORDER BY id",
                r => new LookupItem { Id = r.GetInt32(0), Title = r.GetString(1) });

        public List<LookupItem> GetModels() =>
            _db.GetList("SELECT cm.id, m.title || ' ' || cm.title FROM cartridge_models cm JOIN manufacturers m ON cm.manufacturer_id = m.id",
                r => new LookupItem { Id = r.GetInt32(0), Title = r.GetString(1) });

        public List<Location> GetLocations() =>
            _db.GetList("SELECT id, teacher_fio, cabinet, box FROM locations ORDER BY cabinet",
                r => new Location { Id = r.GetInt32(0), TeacherFio = r.IsDBNull(1) ? "" : r.GetString(1), Cabinet = r.GetString(2), Box = r.GetString(3) });

        public List<CartridgeItem> GetCartridgesByPrinter(int printerId)
        {
            string sql = @"
                SELECT c.id, m.title, cm.title, s.title, l.cabinet, l.box, l.teacher_fio, c.serial_number, c.inventory_number
                FROM cartridges c
                JOIN cartridge_models cm ON c.cartridge_model_id = cm.id
                JOIN manufacturers m ON cm.manufacturer_id = m.id
                JOIN statuses s ON c.status_id = s.id
                JOIN locations l ON c.location_id = l.id
                JOIN printer_cartridge_compatibility pcc ON cm.id = pcc.cartridge_model_id
                WHERE pcc.printer_id = @pid";

            return _db.GetList(sql, r => new CartridgeItem
            {
                Id = r.GetInt32(0),
                Manufacturer = r.GetString(1),
                ModelTitle = r.GetString(2),
                Status = r.GetString(3),
                Cabinet = r.GetString(4),
                Box = r.GetString(5),
                TeacherFio = r.IsDBNull(6) ? "-" : r.GetString(6),
                SerialNumber = r.IsDBNull(7) ? "-" : r.GetString(7),
                InventoryNumber = r.IsDBNull(8) ? "-" : r.GetString(8)
            }, new NpgsqlParameter("pid", printerId));
        }

        // Выдача преподавателю: создает локацию и ставит статус 'Работает'
        public void IssueCartridge(int cartridgeId, string fio, string cabinet, string box)
        {
            ExecuteNonQuery(@"
                WITH new_loc AS (
                    INSERT INTO locations (teacher_fio, cabinet, box) VALUES (@fio, @cab, @box) RETURNING id
                )
                UPDATE cartridges 
                SET status_id = (SELECT id FROM statuses WHERE title = 'Работает'),
                    location_id = (SELECT id FROM new_loc)
                WHERE id = @id;",
                new NpgsqlParameter("fio", fio),
                new NpgsqlParameter("cab", cabinet),
                new NpgsqlParameter("box", box),
                new NpgsqlParameter("id", cartridgeId));
        }

        // Смена статуса и локации (возврат, заправка, ремонт)
        public void UpdateState(int cartridgeId, int statusId, int locationId) =>
            ExecuteNonQuery("UPDATE cartridges SET status_id = @sid, location_id = @lid WHERE id = @id",
                new NpgsqlParameter("sid", statusId), new NpgsqlParameter("lid", locationId), new NpgsqlParameter("id", cartridgeId));

        // Добавление нового картриджа
        public void AddCartridge(int modelId, int statusId, int locationId, string sn, string inv) =>
            ExecuteNonQuery("INSERT INTO cartridges (cartridge_model_id, status_id, location_id, serial_number, inventory_number) VALUES (@mid, @sid, @lid, @sn, @inv)",
                new NpgsqlParameter("mid", modelId), new NpgsqlParameter("sid", statusId), new NpgsqlParameter("lid", locationId),
                new NpgsqlParameter("sn", sn), new NpgsqlParameter("inv", inv));

        // Коллекции Dictionary и HashSet: статистика по статусам и уникальным коробкам
        public string GetSummary(List<CartridgeItem> items)
        {
            var counts = new Dictionary<string, int>();
            var boxes = new HashSet<string>();

            foreach (var item in items)
            {
                boxes.Add(item.Box);
                counts[item.Status] = counts.ContainsKey(item.Status) ? counts[item.Status] + 1 : 1;
            }
            return $"Всего: {items.Count} | Коробок: {boxes.Count}";
        }

        private void ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}