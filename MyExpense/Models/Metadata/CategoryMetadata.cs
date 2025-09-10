using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MyExpense.Models
{
    [MetadataType(typeof(CategoryMetadata))]
    public partial class category { }

    public class CategoryMetadata
    {
        [Required(ErrorMessage = "Category Name is required")]
        [MaxLength(50, ErrorMessage = "Category Name cannot exceed 50 characters")]
        [Display(Name = "Category Name")]
        public string categoryname { get; set; }

        [Required(ErrorMessage = "Category Type is required")]
        [Display(Name = "Category Type")]
        public Guid categorytypeuuid { get; set; }
    }
}