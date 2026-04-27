using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WebApplication1

{

    public class Student
    {

        [Key]

        public int Id { get; set; }

        [Required]

        [MaxLength(100)]

        public string Name { get; set; }

        [Required]

        [MaxLength(50)]

        public string RollNumber { get; set; }

        [Required]

        [MaxLength(100)]

        public string Course { get; set; }

        //[Required]//public DateTime CreatedOn { get; set; }//public DateTime? UpdatedOn { get; set; }    }

    }
}