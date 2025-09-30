using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KingStoreApp.Models;

namespace KingStoreApp.Data
{
    public class KingStoreAppContext : DbContext
    {
        public KingStoreAppContext (DbContextOptions<KingStoreAppContext> options)
            : base(options)
        {
        }

        public DbSet<KingStoreApp.Models.Sarapul> Sarapul { get; set; } = default!;
        public DbSet<KingStoreApp.Models.Votkinsk> Votkinsk { get; set; } = default!;
        public DbSet<KingStoreApp.Models.Durtuli> Durtuli { get; set; } = default!;
        public DbSet<KingStoreApp.Models.Neftekamsk> Neftekamsk { get; set; } = default!;
        public DbSet<KingStoreApp.Models.Remont> Remont { get; set; } = default!;
        public DbSet<KingStoreApp.Models.Preorders> Preorders { get; set; } = default!;
    }
}
