using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkLogix.Core.DTOs.Users
{
    public class UserDetailsDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string RoleName { get; set; } = "";
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int? RoleId { get; set; }
        public int? PermissionGroupId { get; set; }
        public string Password { get; set; } = string.Empty;
        public string PermissionGroupName { get; set; } = string.Empty;

    }
}
