using System.ComponentModel.DataAnnotations;

namespace NoteApplication.Models
{
    public class AddNotesDto
    {
       
        public string Title { get; set; }

        public string? Content { get; set; }

      
    }
}
