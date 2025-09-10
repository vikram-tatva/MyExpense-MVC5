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
        [StringLength(50, ErrorMessage = "Role name cannot be longer than 50 characters")]
        [Display(Name = "User Role")]
        public string rolename { get; set; }
    }
}