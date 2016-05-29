namespace PhotoCatalog
{
    using System.ComponentModel.DataAnnotations;

    public class Images
    {
        public long ID { get; set; }

        [StringLength(500)]
        public string DIRECTORY { get; set; }

        public bool? MOSTRAR { get; set; }
    }
}
