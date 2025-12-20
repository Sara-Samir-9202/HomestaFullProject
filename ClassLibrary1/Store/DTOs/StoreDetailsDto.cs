namespace HomeFinish.Application.Store.DTOs
{
    public class StoreDetailsDto
    {
        public int StoreId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public int TotalProducts { get; set; }
        public int TotalLocations { get; set; }
    }
}