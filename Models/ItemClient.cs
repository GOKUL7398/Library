namespace Library.Models
{
    public class ItemClient
    {
        public int ItemId { get; set; }

        public Item item { get; set; }

        public int ClientID { get; set; }

        public Client client { get; set; }
    }
}
 