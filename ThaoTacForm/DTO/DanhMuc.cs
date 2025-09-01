using System;

namespace ThaoTacForm.DTO
{
   public class DanhMuc
    {
        private string id;
        private string name;

        public DanhMuc()
        {
        }

        public DanhMuc(string id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public DanhMuc(string name)
        {
            this.name = name;
        }

        public string ID { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
    }
}
