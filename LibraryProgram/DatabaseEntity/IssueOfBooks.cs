namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class IssueOfBooks
    {
        [Key]
        public int idIssueOfBooks { get; set; }

        public int idBookCopies { get; set; }

        public int idReaders { get; set; }

        public int idEmployees { get; set; }

        [Column(TypeName = "date")]
        public DateTime dateOfIssue { get; set; }

        [Column(TypeName = "date")]
        public DateTime returnDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? actualReturnDate { get; set; }

        public virtual BookCopies BookCopies { get; set; }

        public virtual Employees Employees { get; set; }

        public virtual Readers Readers { get; set; }
    }
}
