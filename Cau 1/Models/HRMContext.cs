using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Cau_1.Models
{
    public partial class HRMContext : DbContext
    {
        public HRMContext()
            : base("name=HRMContext")
        {
        }

        public virtual DbSet<SanPham> SanPham { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
