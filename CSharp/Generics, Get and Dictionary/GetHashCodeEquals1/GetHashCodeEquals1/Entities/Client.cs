using System;


namespace GetHashCodeEquals1.Entities
{
    class Client
    {
        public string Name { get; private set; }
        public int Id { get; private set; }
        public string Email { get; private set; }

        public Client(string Name, int Id, string Email)
        {
            this.Name = Name;
            this.Id = Id;
            this.Email = Email;
        }

        public override bool Equals(object obj) 
        {
            if(!(obj is Client))
            {
                return false;
            }
            Client client = obj as Client;

            return Id.Equals(client.Id);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
