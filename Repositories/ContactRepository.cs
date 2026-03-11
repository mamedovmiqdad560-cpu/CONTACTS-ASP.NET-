using CONTACTS_.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


namespace CONTACTS_.Repositories
{
    public class ContactRepository
    {
        public static List<Contact> contacts;

        static ContactRepository()
        {
            contacts = new List<Contact>()
            {
                new Contact
                {
                    Id = 1,
                    Name = "Ali",
                    Lastname = "Mammadov",
                    Number = "+994501234567",
                    Email = "ali.mammadov@gmail.com",
                  
                },

                new Contact
                {
                    Id = 2,
                    Name = "Leyla",
                    Lastname = "Huseynova",
                    Number = "+994552345678",
                    Email = "leyla.huseynova@gmail.com",
                    
                },

                new Contact
                {
                    Id = 3,
                    Name = "Kamran",
                    Lastname = "Aliyev",
                    Number = "+994703456789",
                    Email = "kamran.aliyev@gmail.com",
                    
                },

                new Contact
                {
                    Id = 4,
                    Name = "Nigar",
                    Lastname = "Ismayilova",
                    Number = "+994775678901",
                },

                new Contact
                {
                    Id = 5,
                    Name = "Rashad",
                    Lastname = "Karimov",
                    Number = "+994505678902",
                
                },

                new Contact
                {
                    Id = 6,
                    Name = "Aysel",
                    Lastname = "Guliyeva",
                    Number = "+994552112233",
                    Email = "aysel.guliyeva@gmail.com",
                }
            };
        }

        public static Contact? GetDetails(int ID)
        {
            return contacts.FirstOrDefault(c => c.Id== ID);
        }

        public static void AddContact(Contact contact)
        {
            contacts.Add(contact);
        }

        public static void DeleteContact(int? ID)
        {
            var entity = contacts.FirstOrDefault(c => c.Id == ID);

            if (entity != null)
            {
                contacts.Remove(entity);
            }
        }

        public static void EditContact(Contact contact)
        {
            var entity = contacts.FirstOrDefault(c => c.Id == contact.Id);

            if (entity != null)
            {
                entity.Name = contact.Name;
                entity.Lastname = contact.Lastname;
                entity.Number = contact.Number;
                entity.Email = contact.Email;
                if (!string.IsNullOrEmpty(contact.PhotoPath))
                    entity.PhotoPath = contact.PhotoPath;
            }
        }

    }
}

