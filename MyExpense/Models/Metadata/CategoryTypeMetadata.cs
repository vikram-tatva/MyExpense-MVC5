using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MyExpense.Models
{
    [MetadataType(typeof(CategoryTypeMetadata))]
    public partial class categorytype { }

    public class CategoryTypeMetadata
    {
        [Required(ErrorMessage = "Category Type Name is required")]
        [MaxLength(50, ErrorMessage = "Category Type Name cannot exceed 50 characters")]
        [Display(Name = "Category Type Name")]
        public string categorytypename { get; set; }
    }
}