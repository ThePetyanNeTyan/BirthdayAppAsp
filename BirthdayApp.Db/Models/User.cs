using System.ComponentModel.DataAnnotations.Schema;

namespace BirthdayApp.Db.Models
{
    [Table("users")]
    public class User
    {
        [Column("id")] public int Id { get; set; }

        [Column("name")] public string Name { get; set; }

        [Column("lastname")] public string LastName { get; set; }

        [Column("birthdaydate")] public DateTime Birthday { get; set; }


        public User(int id, string name, string lastName, DateTime birthday)
        {
            Id = id;
            Name = name;
            LastName = lastName;
            Birthday = birthday;
        }
    }
}