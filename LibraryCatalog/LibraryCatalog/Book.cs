using System;

namespace LibraryCatalog.Models
{
    public class Book
    {
        private string _isbn;
        private string _title;
        private string _author;
        private int _year;
        private int _copies;

        public string ISBN
        {
            get => _isbn;
            set => _isbn = string.IsNullOrWhiteSpace(value) ? "N/A" : value;
        }

        public string Title
        {
            get => _title;
            set => _title = string.IsNullOrWhiteSpace(value) ? "Untitled" : value;
        }

        public string Author
        {
            get => _author;
            set => _author = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
        }

        public int Year
        {
            get => _year;
            set => _year = (value < 1450 || value > DateTime.Now.Year) ? 1450 : value;
        }

        public int Copies
        {
            get => _copies;
            set => _copies = value < 0 ? 0 : value;
        }

     
        public Book()
        {
            ISBN = "000";
            Title = "Untitled";
            Author = "Unknown";
            Year = 1450;
            Copies = 0;
        }

        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            Copies = copies;
        }

        public override string ToString()
        {
            return $"{Title} ({ISBN})";
        }
    }
}