using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.Data
{
    public class MyFirstWebAPIContext : DbContext
    {
        public MyFirstWebAPIContext (DbContextOptions<MyFirstWebAPIContext> options)
            : base(options)
        {
        }

        public DbSet<MyFirstWebAPI.Models.Student> Student { get; set; } = default!;
        public DbSet<MyFirstWebAPI.Models.Course> Course { get; set; } = default!;
    }
}
