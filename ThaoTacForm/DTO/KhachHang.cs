using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThaoTacForm.DTO
{
    public class KhachHang
    {
        private string id;
        private string name;
        private string sex;
        private DateTime dateOfBirth;
        private string address;
        private string phoneNumber;

        public KhachHang()
        {
        }

        public KhachHang(string id, string name, string sex, DateTime dateOfBirth, string address, string phoneNumber)
        {
            this.id = id;
            this.name = name;
            this.sex = sex;
            this.dateOfBirth = dateOfBirth;
            this.address = address;
            this.phoneNumber = phoneNumber;
        }

        public string ID { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Sex { get => sex; set => sex = value; }
        public DateTime DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }
        public string Address { get => address; set => address = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
    }
}
