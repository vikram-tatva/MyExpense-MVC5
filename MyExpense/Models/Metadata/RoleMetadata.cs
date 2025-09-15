using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MyExpense.Models
{
    [MetadataType(typeof(RoleMetadata))]
    public partial class role
    {
    }

    public class RoleMetadata
    {
        [Required(ErrorMessage = "Role name is required")]
        [MaxLength(50, ErrorMessage = "Role name cannot be longer than 50 characters")]
        [Display(Name = "User Role")]
        public string rolename { get; set; }

        [Required(ErrorMessage = "Role code is required")]
        [MaxLength(10, ErrorMessage = "Role code cannot be longer than 20 characters")]
        [Display(Name = "Role Code")]
        public string rolecode { get; set; }
    }
}