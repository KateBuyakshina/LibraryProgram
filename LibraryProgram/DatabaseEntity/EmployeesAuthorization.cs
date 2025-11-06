namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EmployeesAuthorization")]
    public partial class EmployeesAuthorization
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int idEmployees { get; set; }

        [Required]
        [StringLength(50)]
        public string login { get; set; }

        [Required]
        [StringLength(255)]
        public string password { get; set; }

        public virtual Employees Employees { get; set; }
    }
}
