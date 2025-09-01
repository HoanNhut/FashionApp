using System;

namespace ThaoTacForm.DTO
{
    public class ChiTietHoaDon
    {
        private string id;
        private string idHD;
        private string idSP;
        private int quantity;

        public ChiTietHoaDon()
        {
        }

        public ChiTietHoaDon(string idHD, string idSP, int quantity)
        {
            this.idHD = idHD;
            this.idSP = idSP;
            this.quantity = quantity;
        }

        public ChiTietHoaDon(string id, string idHD, string idSP, int quantity)
        {
            this.id = id;
            this.idHD = idHD;
            this.idSP = idSP;
            this.quantity = quantity;
        }

        public string Id { get => id; set => id = value; }
        public string IdHD { get => idHD; set => idHD = value; }
        public string IdSP { get => idSP; set => idSP = value; }
        public int Quantity { get => quantity; set => quantity = value; }
    }
}
