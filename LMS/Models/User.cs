using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string MobileNumber { get; set; }
        public DateTime CreatedOn { get; set; }

        public UserType UserType { get; set; }=UserType.NONE;
        public AccountStatus AccountStatus {  get; set; }=AccountStatus.UNAPPROVED;
    }

    public enum UserType
    {
        NONE,ADMIN,STUDENT
    }

    public enum AccountStatus
    {
        UNAPPROVED,ACTIVE,BLOCKED
    }

    public class BookCategory
    {
        [Key]
        public int Id { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }

    }


    public class Book
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author {  get; set; }
        public float Price { get;set; }
        public bool Ordered { get; set; }
        public int BookCategoryId {  get; set; }
        public BookCategory? BookCategory { get; set; }
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public DateTime OrderedDate { get; set; }
        public bool Returned { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int FinePaid {  get; set; }
        public User? User { get; set; }
        public Book? Book { get; set; }
    }
}
