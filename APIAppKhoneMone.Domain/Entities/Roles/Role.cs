using APIAppKhoneMone.Domain.Entities.RoleMenus;
using APIAppKhoneMone.Domain.Entities.UserRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIAppKhoneMone.Domain.Entities.Roles
{
    public class Role
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Int16 TypeRole { get; set; }
        public bool IsSeen { get; set; } = true;
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();
    }
}
