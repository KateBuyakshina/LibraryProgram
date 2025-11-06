namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Authors
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Authors()
        {
            BookAuthors = new HashSet<BookAuthors>();
        }

        [Key]
        public int idAuthors { get; set; }

        [Required]
        [StringLength(50)]
        public string nameAuthors { get; set; }

        [Required]
        [StringLength(50)]
        public string surnameAuthors { get; set; }

        [Required]
        [StringLength(50)]
        public string patronymicAuthors { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BookAuthors> BookAuthors { get; set; }
    }
}
