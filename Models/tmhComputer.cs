using System.ComponentModel.DataAnnotations;

namespace TranMinhHieu_231230780_de01.Models
{
    public class tmhComputer
    {
        [Key]
        public int tmhID { get; set; }
        public string tmhComName { get; set; }
        public decimal tmhComPrice { get; set; }
        public string tmhComImage { get; set; }
        public bool tmhComStatus{ get; set; }

    }
}
