using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();

        public Form1()
        {
            InitializeComponent();
        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Fill all required fields.");
                return;
            }

            if (!int.TryParse(textBox4.Text, out int year) ||
                !int.TryParse(textBox5.Text, out int copies))
            {
                MessageBox.Show("Invalid Year or Copies.");
                return;
            }

            Book newBook = new Book(
                textBox1.Text, 
                textBox2.Text, 
                textBox3.Text, 
                year,
                copies
            );

            books.Add(newBook);
            RefreshList();
            ClearFields();
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                books.RemoveAt(listBox1.SelectedIndex);
                RefreshList();
            }
        }

       
        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

       
        private void RefreshList()
        {
            listBox1.Items.Clear();

            foreach (var book in books)
            {
                listBox1.Items.Add(book);
            }
        }

      
        private void ClearFields()
        {
            textBox1.Clear(); 
            textBox2.Clear(); 
            textBox3.Clear(); 
            textBox4.Clear(); 
            textBox5.Clear(); 

            textBox1.Focus();
        }
    }
}
