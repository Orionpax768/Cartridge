using System;
using System.Collections.Generic;
using Npgsql;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cartridge
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
    }

    // Универсальный класс для справочников (Принтеры, Статусы, Модели)
    public class LookupItem : BaseEntity
    {
        public string Title { get; set; }
        public override string ToString() => Title;
    }

    public class Location : BaseEntity
    {
        public string TeacherFio { get; set; }
        public string Cabinet { get; set; }
        public string Box { get; set; }
        public override string ToString() => $"{Cabinet} ({Box}) {TeacherFio}".Trim();
    }

    public class CartridgeItem : BaseEntity
    {
        public string Manufacturer { get; set; }
        public string ModelTitle { get; set; }
        public string Status { get; set; }
        public string Cabinet { get; set; }
        public string Box { get; set; }
        public string TeacherFio { get; set; }
        public string SerialNumber { get; set; }
        public string InventoryNumber { get; set; }
    }
}