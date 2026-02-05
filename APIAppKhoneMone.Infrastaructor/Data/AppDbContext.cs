using APIAppKhoneMone.Domain.Entities.Menus;
using APIAppKhoneMone.Domain.Entities.RoleMenus;
using APIAppKhoneMone.Domain.Entities.Roles;
using APIAppKhoneMone.Domain.Entities.UserRoles;
using APIAppKhoneMone.Domain.Entities.Users;
using Azure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace APIAppKhoneMone.Infrastaructor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();

        public DbSet<Role> Roles { get; set; }
        
        public DbSet<UserRole> UserRoles { get; set; }
        
        public DbSet<Menu> Menus { get; set; }
        public DbSet<RoleMenu> RoleMenus { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Role>(b =>
            {

                b.Property(x => x.Name).HasMaxLength(250).IsRequired();

            });

            modelBuilder.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });

            modelBuilder.Entity<RoleMenu>(b =>
            {
                b.HasKey(rm => new { rm.RoleId, rm.MenuId });

                b.HasOne(rm => rm.Role)
                 .WithMany(r => r.RoleMenus)
                 .HasForeignKey(rm => rm.RoleId);

                b.HasOne(rm => rm.Menu)
                 .WithMany(m => m.RoleMenus)
                 .HasForeignKey(rm => rm.MenuId);

                //    b.HasOne(rm => rm.Permission)
                //.WithMany(m => m.RoleMenus)
                //.HasForeignKey(rm => rm.PermissionId);


            });

            // ---------------- Menu ----------------
            modelBuilder.Entity<Menu>(b =>
            {
                b.HasKey(m => m.Id);
                b.Property(m => m.Name).HasMaxLength(200).IsRequired();
                b.Property(m => m.Url).HasMaxLength(500);
                b.Property(t => t.IsDefault).HasDefaultValue(false);
                b.HasOne(m => m.Parent)
                 .WithMany(p => p.Children)
                 .HasForeignKey(m => m.ParentId)
                 .OnDelete(DeleteBehavior.Restrict); // حذف منوی والد، فرزندان حذف نشوند

            });


            // ---------------- User ----------------
            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(u => u.Id);
                b.Property(u => u.Name).HasMaxLength(100).IsRequired();
                b.Property(u => u.Email).HasMaxLength(200);
                b.Property(u => u.FullName).HasMaxLength(200);
                b.Property(u => u.MobileNumber).HasMaxLength(200).IsRequired();
                b.Property(u => u.PasswordHash).IsRequired();
                b.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
                b.Property(r => r.IsActive).HasDefaultValue(true);
               

                //b.HasMany(u => u.Projects)
                // .WithOne(p => p.User)
                // .HasForeignKey(p => p.UserId);

            });
        }
    }
}
