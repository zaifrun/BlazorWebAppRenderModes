namespace BlazorAppWebApp.Client.Models
{
    public class Customer
    {

        public string Id { get; set; }

        public string Name { get; set; }

        public Customer(string id = "", string name = "")
        {
            this.Id = id;
            this.Name = name;
        }
    }
}
