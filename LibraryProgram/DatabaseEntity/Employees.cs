namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Employees
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Employees()
        {
            IssueOfBooks = new HashSet<IssueOfBooks>();
        }

        [Key]
        public int idEmployees { get; set; }

        [Required]
        [StringLength(50)]
        public string nameEmployees { get; set; }

        [Required]
        [StringLength(50)]
        public string surnameEmployees { get; set; }

        [Required]
        [StringLength(50)]
        public string patronymicEmployee { get; set; }

        public int idPositions { get; set; }

        [Required]
        [StringLength(20)]
        public string phoneEmployees { get; set; }

        [Required]
        [StringLength(100)]
        public string emailEmployees { get; set; }

        public virtual EmployeesAuthorization EmployeesAuthorization { get; set; }

        public virtual Positions Positions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<IssueOfBooks> IssueOfBooks { get; set; }
    }
}
