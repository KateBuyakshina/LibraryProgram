namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Books
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Books()
        {
            BookAuthors = new HashSet<BookAuthors>();
            BookCopies = new HashSet<BookCopies>();
        }

        [Key]
        public int idBooks { get; set; }

        [Required]
        [StringLength(255)]
        public string booksTitle { get; set; }

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; }

        public int? publishedYear { get; set; }

        public int pageCount { get; set; }

        public int idPublishers { get; set; }

        public int idGenres { get; set; }

        public int idCovers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BookAuthors> BookAuthors { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BookCopies> BookCopies { get; set; }

        public virtual Covers Covers { get; set; }

        public virtual Genres Genres { get; set; }

        public virtual Publishers Publishers { get; set; }
    }
}
