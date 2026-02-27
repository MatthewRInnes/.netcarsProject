using System;
using Microsoft.EntityFrameworkCore;
using CarsEntities;

namespace CarsContext
{
    public class CarsDatabase : DbContext
    {
        // YOU HAD WRONG: Line 9 was "DbSet<car>{" - missing property name "Cars" and wrong casing (lowercase "car" should be capital "Car")
        // Fixed to: DbSet<Car> Cars - capital C in Car, and property name Cars matches the table name
        public DbSet<Car> Cars { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This tells the program to use a database file called Cars.db in the project folder
            optionsBuilder.UseSqlite("Filename=Cars.db");
        }
    }
}
