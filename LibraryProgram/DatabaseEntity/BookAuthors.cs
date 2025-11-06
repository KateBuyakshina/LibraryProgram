namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BookAuthors
    {
        [Key]
        public int idBookAuthors { get; set; }

        public int idBooks { get; set; }

        public int idAuthors { get; set; }

        public virtual Authors Authors { get; set; }

        public virtual Books Books { get; set; }
    }
}
