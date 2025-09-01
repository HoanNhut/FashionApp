using System;

namespace ThaoTacForm.DTO
{
     public class HoaDon
    {
        private string id;
        private DateTime ngayLap;
        private DateTime ngayBan;
        private string idKH;

        public HoaDon()
        {
        }

        public HoaDon(DateTime ngayLap, DateTime ngayBan, string idKH)
        {
            this.ngayLap = ngayLap;
            this.ngayBan = ngayBan;
            this.idKH = idKH;
        }

        public HoaDon(string id, DateTime ngayLap, DateTime ngayBan, string idKH)
        {
            this.id = id;
            this.ngayLap = ngayLap;
            this.ngayBan = ngayBan;
            this.idKH = idKH;
        }

        public string ID { get => id; set => id = value; }
        public DateTime NgayLap { get => ngayLap; set => ngayLap = value; }
        public DateTime NgayBan { get => ngayBan; set => ngayBan = value; }
        public string IDKH { get => idKH; set => idKH = value; }
    }
}
