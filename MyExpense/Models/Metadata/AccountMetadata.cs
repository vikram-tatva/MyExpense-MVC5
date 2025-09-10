using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MyExpense.Models
{
    [MetadataType(typeof(AccountMetadata))]
    public partial class account { }

    public class AccountMetadata
    {
        [Required(ErrorMessage = "Account Name is required")]
        [MaxLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        [Display(Name = "Account Name")]
        public string accountname { get; set; }

        [Required(ErrorMessage = "Balance is required")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Balance must be between 0.01 and 99,999,999.99")]
        [Display(Name = "Balance")]
        [DataType(DataType.Currency)]
        public decimal balance { get; set; }

        [MaxLength(40, ErrorMessage = "Account Number cannot exceed 40 characters")]
        [Display(Name = "Account Number")]
        public string accountnumber { get; set; }

        [MaxLength(100, ErrorMessage = "Bank Name cannot exceed 100 characters")]
        [Display(Name = "Bank Name")]
        public string bankname { get; set; }

        [Display(Name = "Account Status")]
        public Nullable<bool> isactive { get; set; }
    }
}