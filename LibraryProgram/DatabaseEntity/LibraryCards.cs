namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class LibraryCards
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int cardNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime issueDateLibraryCards { get; set; }

        [Column(TypeName = "date")]
        public DateTime? expirationDate { get; set; }

        public int idCardStatuses { get; set; }

        public virtual CardStatuses CardStatuses { get; set; }

        public virtual Readers Readers { get; set; }
    }
}
