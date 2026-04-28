namespace WaveTShirtDigitSell.Entities.Shared
{
    /// <summary>
    /// Base entity with common audit fields.
    /// </summary>
    public abstract class BaseEntity
    {
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
