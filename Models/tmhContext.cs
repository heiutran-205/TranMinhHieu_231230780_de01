using Microsoft.EntityFrameworkCore;

namespace TranMinhHieu_231230780_de01.Models
{
    public class tmhContext: DbContext
    {
        public tmhContext(DbContextOptions<tmhContext> options) : base(options) { }
        public DbSet<tmhComputer> tmhComputer { get; set; }
    }
}
