using System;
using System.Collections.Generic;
using Lvl7_Takehome.Models;
using Microsoft.EntityFrameworkCore;

namespace Lvl7_Takehome.Models
{
    public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : DbContext(options)
    {
        public DbSet<ActivityItem> ActivityItems { get; set; }
    }
}