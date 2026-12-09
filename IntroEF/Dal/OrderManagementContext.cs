using IntroEF.Domain;
using IntroEF.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace IntroEF.Dal
{
    public class OrderManagementContext : DbContext
    {

        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationUtil.GetConnectionString("OrderDbConnection")).EnableSensitiveDataLogging().LogTo(Console.WriteLine, LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Customer>().ToTable("TBL_CUSTOMER").HasKey(c => c.Id);

            //modelBuilder.Entity<Customer>().Property(c => c.Name).HasColumnName("COL_NAME").IsRequired(true);

            modelBuilder.Entity<Customer>().Property(c => c.TotalRevenue).HasPrecision(18, 2);

            //modelBuilder.Entity<Customer>().HasOne(c => c.Address).WithOne().HasForeignKey<Customer>();

            modelBuilder.Entity<Customer>().OwnsOne(c => c.Address);

            modelBuilder.Entity<Customer>().HasMany(c => c.Orders).WithOne(o => o.Customer).IsRequired(true);
        }
    }
}
