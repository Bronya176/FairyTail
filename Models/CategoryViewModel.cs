using System.Collections.Generic;
using FairyTail.Models;

namespace FairyTail.Models
{
    public class CategoryViewModel
    {
        public List<Category> Categories { get; set; }
        public List<SubCategory> SubCategories { get; set; }
    }
}