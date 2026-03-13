using System;

namespace S_market
{
    public class Order
    {
        public int id { get; set; }
        public int id_order { get; set; }
        public long id_owner { get; set; }
        public decimal? price { get; set; }
        public int id_product { get; set; }
        public string? color { get; set; }
        public string? size { get; set; }
        public string? description { get; set; }
        public int status { get; set; }
        public DateTime? databye { get; set; }
        public int? invoice { get; set; }
    }
}
