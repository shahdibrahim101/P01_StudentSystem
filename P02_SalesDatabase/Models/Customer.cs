using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; } = null!;

        public string CreaditCardNumber { get; set; } = null!;

        public ICollection<Sale> Sales { get; set; }
            = new List<Sale>();
    }
}