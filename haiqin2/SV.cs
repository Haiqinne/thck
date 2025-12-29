using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace haiqin2
{
    internal class SV
    {
        [DisplayName("Ma sinh vien")]
        public string MaSV {  get; set; }

        [DisplayName("Ho ten")]
        public string HoTen { get; set; }

        [DisplayName("Diem trung binh")]

        public float DiemTB { get; set; }

        [DisplayName("Lop")]
        public string Lop { get; set; }


    }
}
