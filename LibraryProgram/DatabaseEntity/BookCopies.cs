namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BookCopies
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BookCopies()
        {
            IssueOfBooks = new HashSet<IssueOfBooks>();
        }

        [Key]
        public int idBookCopies { get; set; }

        public int idBooks { get; set; }

        public int idBookCopyStatuses { get; set; }

        public virtual Books Books { get; set; }

        public virtual BookCopyStatuses BookCopyStatuses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<IssueOfBooks> IssueOfBooks { get; set; }
    }
}
