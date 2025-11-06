namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Readers
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Readers()
        {
            IssueOfBooks = new HashSet<IssueOfBooks>();
        }

        [Key]
        public int idReaders { get; set; }

        [Required]
        [StringLength(50)]
        public string nameReaders { get; set; }

        [Required]
        [StringLength(50)]
        public string surnameReaders { get; set; }

        [Required]
        [StringLength(50)]
        public string patronymicReaders { get; set; }

        [Required]
        [StringLength(20)]
        public string phoneReaders { get; set; }

        [Required]
        [StringLength(100)]
        public string emailReaders { get; set; }

        [Required]
        [StringLength(255)]
        public string addressReaders { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<IssueOfBooks> IssueOfBooks { get; set; }

        public virtual LibraryCards LibraryCards { get; set; }
    }
}
