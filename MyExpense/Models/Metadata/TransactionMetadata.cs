using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MyExpense.Models
{
    [MetadataType(typeof(TransactionMetadata))]
    public partial class transaction { }

    public class TransactionMetadata
    {
        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(300, ErrorMessage = "Description cannot exceed 300 characters.")]
        [Display(Name = "Description")]
        public string description { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Amount must be between 0.01 and 99,999,999.99.")]
        [Display(Name = "Amount")]
        [DataType(DataType.Currency)]
        public decimal amount { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [Display(Name = "Category")]
        public Guid categoryid { get; set; }

        [Required(ErrorMessage = "Transaction date is required.")]
        [Display(Name = "Transaction Date")]
        [DataType(DataType.Date)]
        public DateTime createddate { get; set; }
    }
}