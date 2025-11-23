namespace lab3
{
    public class Item
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Rating { get; set; }

        public bool Validate()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Surname) &&
                   Rating >= 0 && Rating <= 100;
        }
    }
}