using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Models
{
    public class Product : Entity
    {
        public float Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now; //ustalamy wartość domyślną na aktualną datę i czas

        public string Info => $"{Name} - {Price} - {CreatedAt}";

        public string? DefaultString { get; set; }
        public bool DefaultBool { get; set; }
        public int DefaultInt { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public int IgnoredProperty { get; set; } = 55;

        public override string ToString()
        {
           return base.ToString() + $" - {Price} - {CreatedAt}";
        }
    }
}
