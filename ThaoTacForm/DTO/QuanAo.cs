using System;


namespace ThaoTacForm.DTO
{
    public class QuanAo
    {
        private string id;
        private string name;
        private float price;
        private string idCategory;

        public QuanAo()
        {
        }

        public QuanAo(string id, string name, float price, string idCategory)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.idCategory = idCategory;
        }

        public QuanAo(string name, float price, string idCategory)
        {
            this.name = name;
            this.price = price;
            this.idCategory = idCategory;
        }

        public string ID { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public float Price { get => price; set => price = value; }
        public string IDCategory { get => idCategory; set => idCategory = value; }
    }
}
